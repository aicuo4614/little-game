using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace LittleGame.Client.Editor
{
    /// <summary>原本地候选的隔离外形和动作证据，不注册运行角色。</summary>
    internal static class LocalRosterReview
    {
        private const string Report = "Reports/Design/20261201-unit-roster";
        private const string Output = "Assets/LittleGame/Art/LocalRosterTrials";
        private static readonly Dictionary<string, Material> Converted = new Dictionary<string, Material>();

        [MenuItem("Little Game/Characters/Build Local Roster Review")]
        public static void Build()
        {
            BuildManifest("local-source-manifest.json", "local-review.json");
        }

        [MenuItem("Little Game/Characters/Build Supplement Local Trials")]
        public static void BuildSupplement()
        {
            BuildManifest("supplement-local-manifest.json", "supplement-local-trials.json");
        }

        private static void BuildManifest(string manifestFile, string reportFile)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            Directory.CreateDirectory(Output + "/Materials");
            Directory.CreateDirectory(Output + "/Prefabs");
            Directory.CreateDirectory(Report + "/unity/local");
            Converted.Clear();
            var manifest = JObject.Parse(File.ReadAllText(Report + "/" + manifestFile));
            var records = new JArray();
            foreach (JObject row in (JArray)manifest["samples"])
            {
                string id = (string)row["id"], path = (string)row["prefab"];
                var record = new JObject { ["id"] = id, ["source"] = path,
                    ["runtimeIntegratedAsNewHero"] = false, ["fullAnimationAcceptance"] = false };
                records.Add(record);
                GameObject instance = null;
                try
                {
                    // 原Berserker Prefab只有剑的Renderer；改拍同目录真实身体模型，保留原始来源。
                    string renderPath = id == "O02" ? path.Replace("Prefabs/Berserker.prefab", "Models/orc_warrior2_new.FBX") : path;
                    if (id == "U08") renderPath = path.Replace("Prefabs/SpecterDefault.prefab", "Meshes/SpecterMesh.fbx");
                    record["renderSource"] = renderPath;
                    var asset = AssetDatabase.LoadAssetAtPath<GameObject>(renderPath);
                    if (!asset) throw new FileNotFoundException(path);
                    instance = UnityEngine.Object.Instantiate(asset);
                    instance.name = id;
                    foreach (var behaviour in instance.GetComponentsInChildren<MonoBehaviour>(true))
                        if (behaviour) UnityEngine.Object.DestroyImmediate(behaviour);
                    foreach (var transform in instance.GetComponentsInChildren<Transform>(true))
                        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(transform.gameObject);
                    foreach (var collider in instance.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(collider);
                    foreach (var light in instance.GetComponentsInChildren<Light>(true)) UnityEngine.Object.DestroyImmediate(light);
                    foreach (var camera in instance.GetComponentsInChildren<Camera>(true)) UnityEngine.Object.DestroyImmediate(camera);
                    var materialNotes = new JArray();
                    foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    {
                        if (renderer is ParticleSystemRenderer) { renderer.enabled = false; continue; }
                        if (!(bool)row["existing"])
                        {
                            var fallback = id == "O02" ? AssetDatabase.LoadAssetAtPath<Material>(path.Replace("Prefabs/Berserker.prefab", "Materials/orc_mat.mat")) : null;
                            if (id == "U08") fallback = AssetDatabase.LoadAssetAtPath<Material>(path.Replace("Prefabs/SpecterDefault.prefab", "Materials/PolyartDefault.mat"));
                            renderer.sharedMaterials = renderer.sharedMaterials.Select(m => Convert(fallback ? fallback : m, id, materialNotes)).ToArray();
                        }
                        if (renderer is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
                    }
                    record["materialNotes"] = materialNotes;
                    var clips = Clips(instance, row).Distinct().ToArray();
                    record["rigs"] = new JArray(instance.GetComponentsInChildren<Animator>(true).Select(a => new JObject {
                        ["node"] = a.name, ["humanoid"] = a.isHuman, ["validAvatar"] = a.avatar && a.avatar.isValid }));
                    foreach (var animator in instance.GetComponentsInChildren<Animator>(true)) animator.applyRootMotion = false;
                    record["availableClips"] = new JArray(clips.Select(c => new JObject { ["name"] = c.name,
                        ["file"] = AssetDatabase.GetAssetPath(c), ["length"] = c.length, ["humanMotion"] = c.isHumanMotion }));
                    var renderers = ExpansionCharacterTrials.Visible(instance);
                    if (renderers.Length == 0) throw new InvalidOperationException("No visible mesh");
                    if (renderers.All(r => ExpansionCharacterTrials.MeshIdentity(r).EndsWith(":no-mesh")))
                        throw new InvalidOperationException("Source prefab has renderers but no mesh; cannot use blank image as appearance evidence");
                    record["meshParts"] = new JArray(renderers.Select(ExpansionCharacterTrials.MeshIdentity));
                    record["materials"] = new JArray(renderers.SelectMany(r => r.sharedMaterials).Where(m => m).Distinct()
                        .Select(m => AssetDatabase.GetAssetPath(m) + ":" + m.shader.name));
                    var holder = new GameObject(id + "_Review");
                    instance.transform.SetParent(holder.transform, false);
                    var bounds = ExpansionCharacterTrials.BoundsOf(renderers);
                    instance.transform.localScale *= 1.3f / Mathf.Max(.01f, bounds.size.y);
                    bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(instance));
                    instance.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    string prefab = Output + "/Prefabs/" + id + ".prefab";
                    PrefabUtility.SaveAsPrefabAsset(holder, prefab);
                    UnityEngine.Object.DestroyImmediate(holder); instance = null;
                    record["prefab"] = prefab;
                    var actions = new JObject();
                    Capture(prefab, id, "reference", null, 0);
                    foreach (string action in new[] { "idle", "walk", "attack" })
                    {
                        var clip = Pick(clips, action, id);
                        Capture(prefab, id, action, clip, action == "attack" ? .45f : .25f);
                        actions[action] = new JObject { ["clip"] = clip ? clip.name : null,
                            ["file"] = clip ? AssetDatabase.GetAssetPath(clip) : null,
                            ["sampled"] = clip != null,
                            ["image"] = Report + "/unity/local/" + id + "-" + action + ".png" };
                    }
                    record["actions"] = actions;
                    record["status"] = "isolated_pose_review_not_animation_acceptance";
                }
                catch (Exception error) { record["status"] = "failed"; record["error"] = error.ToString(); }
                finally { if (instance) UnityEngine.Object.DestroyImmediate(instance); }
            }
            AssetDatabase.SaveAssets();
            File.WriteAllText(Report + "/unity/" + reportFile, new JObject {
                ["scope"] = "Isolated Game-camera Roco renders, normalized height for identity comparison; no gameplay, navigation or phone validation",
                ["pipeline"] = GraphicsSettings.currentRenderPipeline ? GraphicsSettings.currentRenderPipeline.name : "BuiltIn",
                ["colorSpace"] = QualitySettings.activeColorSpace.ToString(), ["samples"] = records }.ToString());
            Debug.Log("Local roster review: " + records.Count + " candidates; failures=" + records.Count(r => (string)r["status"] == "failed"));
        }

        private static IEnumerable<AnimationClip> Clips(GameObject instance, JObject row)
        {
            foreach (var animator in instance.GetComponentsInChildren<Animator>(true))
                if (animator.runtimeAnimatorController)
                    foreach (var clip in animator.runtimeAnimatorController.animationClips) if (clip) yield return clip;
            foreach (var animation in instance.GetComponentsInChildren<Animation>(true))
                foreach (AnimationState state in animation) if (state.clip) yield return state.clip;
            var paths = row["animationFiles"] is JArray files ? files.Values<string>() : Enumerable.Empty<string>();
            foreach (string path in paths.Append((string)row["prefab"]).Distinct())
                foreach (var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                    if (!clip.name.StartsWith("__preview__")) yield return clip;
        }
        private static AnimationClip Pick(AnimationClip[] clips, string action, string id)
        {
            string[] keys = action == "idle" ? new[] { "idle", "stand" } :
                action == "walk" ? new[] { "walk forward in place", "run forward in place", "slither forward in place", "crawl forward slow in place", "runforward", "walk", "run", "move", "fly", "crawl" } :
                id == "B01" ? new[] { "Right Slash Attack", "Bite Attack", "attack" } :
                new[] { "attack", "shoot", "slash", "stab", "cast", "bite" };
            var candidates = clips.Where(c => !c.name.Contains("W Root") && !c.name.Contains("RootMotion"));
            // Zelda的人物共用Humanoid动作，施法者选杖，近战优先剑盾；不能按第一个弓动作采样。
            if (id.StartsWith("H") && int.Parse(id.Substring(1)) >= 5)
            {
                string weapon = id == "H08" || id == "H09" ? "MagicWand" : "SwordShield";
                var preferred = candidates.Where(c => (c.name + AssetDatabase.GetAssetPath(c)).IndexOf(weapon, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
                var chosen = keys.Select(k => preferred.FirstOrDefault(c => (c.name + Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(c))).IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)).FirstOrDefault(c => c);
                if (chosen) return chosen;
            }
            return keys.Select(k => candidates.FirstOrDefault(c => (c.name + Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(c))).IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)).FirstOrDefault(c => c);
        }
        private static Material Convert(Material source, string id, JArray notes)
        {
            string key = source ? AssetDatabase.GetAssetPath(source) + ":" + source.name : id + ":missing";
            if (Converted.TryGetValue(key, out var cached)) return cached;
            bool cutout = source && source.HasProperty("_Mode") && Mathf.Approximately(source.GetFloat("_Mode"), 1);
            bool transparent = source && source.HasProperty("_Mode") && source.GetFloat("_Mode") >= 2;
            if (transparent) notes.Add("Source transparent material requires separate review; opaque identity preview only: " + key);
            string file = Output + "/Materials/" + Hash128.Compute(key) + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(file);
            if (!material) { material = new Material(Shader.Find(cutout ? "Roco/CharacterCutout" : "Roco/Character")); AssetDatabase.CreateAsset(material, file); }
            Texture texture = null;
            if (source)
                foreach (string prop in new[] { "_BaseMap", "_MainTex", "_Diffuse", "_Albedo" })
                    if (source.HasProperty(prop) && source.GetTexture(prop)) { texture = source.GetTexture(prop); break; }
            if (!texture && id.StartsWith("H") && int.Parse(id.Substring(1)) >= 5)
            {
                texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Zelda/Mapping/PolyArtTex.TGA");
                notes.Add("Missing embedded FBX diffuse mapped to source Zelda/Mapping/PolyArtTex.TGA for review; not an accepted final material");
            }
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", source && source.HasProperty("_Color") ? source.GetColor("_Color") : Color.white);
            if (source && texture && source.HasProperty("_MainTex"))
            {
                material.SetTextureScale("_BaseMap", source.GetTextureScale("_MainTex"));
                material.SetTextureOffset("_BaseMap", source.GetTextureOffset("_MainTex"));
            }
            material.SetFloat("_DyeStrength", 0); material.SetFloat("_AOStrength", 0);
            material.SetFloat("_ToonLit", 1); material.SetFloat("_ToonMid", .64f); material.SetFloat("_ToonShadow", .32f);
            material.SetFloat("_AmbientStrength", .55f); material.SetFloat("_MaskMetallic", 0);
            material.SetFloat("_OutlineUseSmoothNormal", 0); material.SetFloat("_OutlineWidth", .8f);
            material.SetFloat("_ReceiveShadows", 0); material.EnableKeyword("_RECEIVE_SHADOWS_OFF");
            if (cutout) { material.SetFloat("_Cutoff", .35f); material.SetFloat("_Cull", 0); }
            notes.Add(new JObject { ["source"] = key, ["texture"] = texture ? AssetDatabase.GetAssetPath(texture) : null,
                ["cutout"] = cutout, ["transparentSource"] = transparent, ["missingMaterial"] = !source });
            EditorUtility.SetDirty(material); Converted[key] = material;
            return material;
        }
        private static void Capture(string prefab, string id, string action, AnimationClip clip, float time)
        {
            var preview = ExpansionCharacterTrials.Preview(true);
            try
            {
                var instance = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefab));
                preview.AddSingleGO(instance);
                var root = instance.transform.GetChild(0).gameObject;
                if (clip)
                {
                    var animator = root.GetComponentInChildren<Animator>(true);
                    var legacy = root.GetComponentInChildren<Animation>(true);
                    var sampleRoot = animator ? animator.gameObject : legacy ? legacy.gameObject : root;
                    var position = sampleRoot.transform.localPosition;
                    var rotation = sampleRoot.transform.localRotation;
                    var scale = sampleRoot.transform.localScale;
                    clip.SampleAnimation(sampleRoot, clip.length * time);
                    // 曲线可覆写FBX轴向及预览归一比例；根运动不用于审阅相机或实战导航。
                    sampleRoot.transform.localPosition = position;
                    sampleRoot.transform.localRotation = rotation;
                    sampleRoot.transform.localScale = scale;
                }
                instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(instance));
                var target = bounds.center;
                preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .72f, bounds.size.x * .72f);
                preview.camera.transform.position = target + new Vector3(.25f, .58f, -1).normalized * 3.4f;
                preview.camera.transform.LookAt(target);
                ExpansionCharacterTrials.Save(preview, 640, 768, Report + "/unity/local/" + id + "-" + action + ".png");
            }
            finally { preview.Cleanup(); }
        }
    }
}
