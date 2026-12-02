using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class EffectLibraryLab
{
    public static void Run()
    {
        if(PlayerSettings.colorSpace!=ColorSpace.Linear){PlayerSettings.colorSpace=ColorSpace.Linear;Debug.Log("VFX observation project switched to Linear to match game scene rendering");}
        var root=Directory.GetParent(Application.dataPath).FullName;
        var jobs=JObject.Parse(File.ReadAllText(Path.Combine(root,"jobs.json")));
        var output=(string)jobs["output"];Directory.CreateDirectory(output);
        var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/ObservationRenderer.asset");
        if(!renderer){renderer=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(renderer,"Assets/ObservationRenderer.asset");}
        var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/ObservationPipeline.asset");
        if(!pipeline){pipeline=UniversalRenderPipelineAsset.Create(renderer);AssetDatabase.CreateAsset(pipeline,"Assets/ObservationPipeline.asset");}
        pipeline.supportsCameraDepthTexture=true;pipeline.supportsCameraOpaqueTexture=true;
        GraphicsSettings.renderPipelineAsset=pipeline;QualitySettings.renderPipeline=pipeline;
        var results=new JArray();var fullTimes=new[]{.05f,.15f,.35f,.7f,1.4f,2.8f};
        var detailIds=jobs["detailIds"] is JArray detailArray?new HashSet<string>(detailArray.Values<string>()):null;
        int index=0;
        foreach(JObject job in jobs["items"])
        {
            string id=(string)job["id"], path=(string)job["path"];
            var times=detailIds==null||detailIds.Contains(id)?fullTimes:new[]{.35f};
            string dir=Path.Combine(output,id.Replace('/',Path.DirectorySeparatorChar));Directory.CreateDirectory(dir);
            string report=Path.Combine(dir,"observation.json");
            if(File.Exists(report)){results.Add(JObject.Parse(File.ReadAllText(report)));continue;}
            var row=new JObject{["id"]=id,["path"]=path,["sampleMode"]=times.Length==6?"six-timestamp-representative":"single-timestamp-overview",["activeColorSpace"]=QualitySettings.activeColorSpace.ToString(),["context"]="Unity2022.3 URP14 isolated preview, no Bloom, 30-degree camera, fixed particle seeds; not game validation"};
            PreviewRenderUtility preview=null;var clones=new List<Material>();
            try
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if(!prefab)throw new Exception("Prefab not loadable");
                preview=new PreviewRenderUtility();
                var camera=preview.camera;camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.075f,.09f,.12f,1);camera.nearClipPlane=.01f;camera.farClipPlane=1000;
                preview.lights[0].intensity=1.2f;preview.lights[0].transform.rotation=Quaternion.Euler(45,30,0);
                preview.lights[1].intensity=.5f;preview.ambientColor=new Color(.5f,.5f,.5f);
                var instance=UnityEngine.Object.Instantiate(prefab);preview.AddSingleGO(instance);
                instance.transform.position=Vector3.zero;
                row["missingScripts"]=instance.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
                foreach(var t in instance.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                foreach(var light in instance.GetComponentsInChildren<Light>(true))light.enabled=false;
                var particles=instance.GetComponentsInChildren<ParticleSystem>(true);
                row["particleTiming"]=new JArray(particles.Select(p=>new JObject{["name"]=p.name,["duration"]=p.main.duration,["loop"]=p.main.loop,["startDelayMax"]=p.main.startDelay.constantMax,["startLifetimeMax"]=float.IsInfinity(p.main.startLifetime.constantMax)?(JToken)"infinite":new JValue(p.main.startLifetime.constantMax),["simulationSpace"]=p.main.simulationSpace.ToString(),["scalingMode"]=p.main.scalingMode.ToString()}));
                var animators=instance.GetComponentsInChildren<Animator>(true);
                row["animatorCount"]=animators.Length;
                foreach(var p in particles){p.useAutoRandomSeed=false;p.randomSeed=173;}
                var roots=particles.Where(p=>!p.transform.parent || p.transform.parent.GetComponentInParent<ParticleSystem>()==null).ToArray();
                var renderers=instance.GetComponentsInChildren<Renderer>(true);
                var adapted=new JArray();row["previewMaterialAdaptations"]=adapted;
                foreach(var r in renderers)
                {
                    var mats=r.sharedMaterials;
                    for(int m=0;m<mats.Length;m++)
                    {
                        if(!mats[m]||!mats[m].shader)continue;
                        string original=mats[m].shader.name;
                        if(!original.StartsWith("Hovl/"))continue;
                        string suffix=original.Substring(original.LastIndexOf('/')+1);
                        string graph="HS_"+suffix;
                        if(suffix=="Add_CenterGlow"||suffix=="Blend_CenterGlow")graph="HS_Blend_CG";
                        var paths=AssetDatabase.FindAssets(graph+" t:Shader").Select(AssetDatabase.GUIDToAssetPath).Where(p=>Path.GetFileNameWithoutExtension(p)==graph).ToArray();
                        var target=paths.Select(p=>AssetDatabase.LoadAssetAtPath<Shader>(p)).FirstOrDefault(s=>s);
                        if(!target)continue;
                        var material=new Material(mats[m]);clones.Add(material);material.shader=target;
                        if(suffix=="Add_CenterGlow")
                        {
                            if(material.HasProperty("_Blend"))material.SetFloat("_Blend",2);
                            if(material.HasProperty("_SrcBlend"))material.SetFloat("_SrcBlend",5);
                            if(material.HasProperty("_DstBlend"))material.SetFloat("_DstBlend",1);
                        }
                        mats[m]=material;adapted.Add(new JObject{["material"]=material.name,["from"]=original,["to"]=target.name,["note"]="observation-only material clone; source not changed"});
                    }
                    r.sharedMaterials=mats;
                }
                row["particleSystemCount"]=particles.Length;
                row["materials"]=new JArray(renderers.SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct().Select(m=>new JObject{["name"]=m.name,["shader"]=m.shader?m.shader.name:null,["supported"]=m.shader&&m.shader.isSupported}));
                var samples=new JArray();row["samples"]=samples;
                var bounds=new Bounds(Vector3.zero,Vector3.one);bool hasBounds=false;
                // Measure once, then use one camera framing for all six timestamps.
                foreach(float time in times)
                {
                    foreach(var p in roots)p.Simulate(time,true,true,true);
                    foreach(var animator in animators){var clip=animator.runtimeAnimatorController?animator.runtimeAnimatorController.animationClips.FirstOrDefault():null;if(clip)clip.SampleAnimation(animator.gameObject,Mathf.Min(time,clip.length));}
                    foreach(var r in renderers)if(r.enabled&&r.gameObject.activeInHierarchy&&r.bounds.size.sqrMagnitude>0&&r.bounds.size.magnitude<500){if(!hasBounds){bounds=r.bounds;hasBounds=true;}else bounds.Encapsulate(r.bounds);}
                }
                row["boundsCenter"]=JToken.FromObject(new[]{bounds.center.x,bounds.center.y,bounds.center.z});
                row["boundsSize"]=JToken.FromObject(new[]{bounds.size.x,bounds.size.y,bounds.size.z});
                float size=Mathf.Clamp(Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z)*.65f,.8f,100);
                camera.orthographicSize=size;camera.transform.position=bounds.center+Quaternion.Euler(30,0,0)*new Vector3(0,0,-200);camera.transform.LookAt(bounds.center);
                var strip=new Texture2D(256*times.Length,256,TextureFormat.RGB24,false);
                for(int capturePass=0;capturePass<2;capturePass++)
                {
                samples.Clear();int minX=256,minY=256,maxX=-1,maxY=-1;
                for(int i=0;i<times.Length;i++)
                {
                    foreach(var p in roots)p.Simulate(times[i],true,true,true);
                    foreach(var animator in animators){var clip=animator.runtimeAnimatorController?animator.runtimeAnimatorController.animationClips.FirstOrDefault():null;if(clip)clip.SampleAnimation(animator.gameObject,Mathf.Min(times[i],clip.length));}
                    preview.BeginPreview(new Rect(0,0,256,256),GUIStyle.none);preview.Render(true);var texture=preview.EndPreview();
                    var rt=RenderTexture.GetTemporary(256,256,0,RenderTextureFormat.ARGB32);Graphics.Blit(texture,rt);
                    var prior=RenderTexture.active;RenderTexture.active=rt;
                    var frame=new Texture2D(256,256,TextureFormat.RGB24,false);frame.ReadPixels(new Rect(0,0,256,256),0,0);frame.Apply();
                    var pixels=frame.GetPixels32();int visible=0,magenta=0;long red=0,green=0,blue=0;
                    foreach(var c in pixels){if(c.r>65||c.g>70||c.b>85){visible++;red+=c.r;green+=c.g;blue+=c.b;}if(c.r>160&&c.b>160&&c.g<70)magenta++;}
                    for(int pixel=0;pixel<pixels.Length;pixel++){var c=pixels[pixel];if(c.r>65||c.g>70||c.b>85){int x=pixel%256,y=pixel/256;minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);}}
                    strip.SetPixels32(i*256,0,256,256,pixels);
                    samples.Add(new JObject{["time"]=times[i],["particles"]=particles.Sum(p=>p.particleCount),["visiblePixels"]=visible,["magentaPixels"]=magenta,["meanVisibleRgb"]=new JArray(visible>0?red/visible:0,visible>0?green/visible:0,visible>0?blue/visible:0)});
                    RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(frame);
                }
                if(capturePass==0&&maxX>=0)
                {
                    float extent=Mathf.Max(maxX-minX+1,maxY-minY+1);
                    float zoom=Mathf.Min(4,160/Mathf.Max(1,extent));
                    if(zoom>1.2f)
                    {
                        float dx=((maxX+minX)*.5f-127.5f)/256*size*2,dy=((maxY+minY)*.5f-127.5f)/256*size*2;
                        camera.transform.position+=camera.transform.right*dx+camera.transform.up*dy;
                        size/=zoom;camera.orthographicSize=size;row["detailZoom"]=zoom;continue;
                    }
                }
                break;
                }
                row["cameraOrthographicSize"]=size;
                strip.Apply();File.WriteAllBytes(Path.Combine(dir,"strip.png"),strip.EncodeToPNG());UnityEngine.Object.DestroyImmediate(strip);
                row["strip"]="strip.png";row["status"]="captured-unreviewed";
            }
            catch(Exception e){row["status"]="blocked";row["error"]=e.ToString();}
            finally{if(preview!=null)preview.Cleanup();foreach(var m in clones)UnityEngine.Object.DestroyImmediate(m);}
            File.WriteAllText(report,row.ToString());results.Add(row);
            if(++index%25==0){File.WriteAllText(Path.Combine(output,"observations.json"),results.ToString());Debug.Log("VFX observations "+index);GC.Collect();}
        }
        File.WriteAllText(Path.Combine(output,"observations.json"),results.ToString());
        Debug.Log("VFX observation capture complete "+results.Count);
    }
}
