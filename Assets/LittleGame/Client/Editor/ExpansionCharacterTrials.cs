using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace LittleGame.Client.Editor
{
    /// <summary>Isolated imported-character previews; does not change recruitment or battle state.</summary>
    internal static class ExpansionCharacterTrials
    {
        private const string Report = "Reports/Design/20261201-unit-roster";
        private const string Output = "Assets/LittleGame/Art/ExpansionTrials";
        private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();

        [MenuItem("Little Game/Characters/Build Expansion Render Trials")]
        public static void Build()
        {
            BuildManifest("trial-source-manifest.json", "trials.json", true);
        }

        [MenuItem("Little Game/Characters/Build Supplement Package Trials")]
        public static void BuildSupplement()
        {
            BuildManifest("supplement-package-manifest.json", "supplement-package-trials.json", false);
        }

        private static void BuildManifest(string manifestFile, string reportFile, bool comparisons)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play before building trials");
            Directory.CreateDirectory(Output + "/Materials");
            Directory.CreateDirectory(Output + "/Prefabs");
            Directory.CreateDirectory(Output + "/Animations");
            Directory.CreateDirectory(Report + "/unity");
            Materials.Clear();
            var manifest = JObject.Parse(File.ReadAllText(Report + "/" + manifestFile));
            var records = new JArray();
            foreach (JObject row in (JArray)manifest["samples"])
            {
                string id = (string)row["id"], path = (string)row["prefab"];
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!source) throw new FileNotFoundException(path);
                var instance = UnityEngine.Object.Instantiate(source);
                try
                {
                    instance.name = id;
                    if (row["animationFiles"] is JArray animationFiles)
                    {
                        string controllerPath = Output + "/Animations/" + id + ".controller";
                        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
                        if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                        var stateMachine = controller.layers[0].stateMachine;
                        foreach (var old in stateMachine.states) stateMachine.RemoveState(old.state);
                        foreach (string file in animationFiles.Values<string>())
                        {
                            var clip = AssetDatabase.LoadAllAssetsAtPath(file).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
                            if (!clip) throw new InvalidOperationException("No clip in " + file);
                            var state = stateMachine.AddState(clip.name); state.motion = clip;
                            if (clip.name.IndexOf("idle", StringComparison.OrdinalIgnoreCase) >= 0) stateMachine.defaultState = state;
                        }
                        instance.GetComponentInChildren<Animator>(true).runtimeAnimatorController = controller;
                        EditorUtility.SetDirty(controller);
                    }
                    foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.sharedMaterials = renderer.sharedMaterials.Select(ConvertMaterial).ToArray();
                        if (renderer is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
                    }
                    foreach (var collider in instance.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(collider);
                    foreach (var camera in instance.GetComponentsInChildren<Camera>(true)) UnityEngine.Object.DestroyImmediate(camera);
                    foreach (var light in instance.GetComponentsInChildren<Light>(true)) UnityEngine.Object.DestroyImmediate(light);
                    foreach (var animator in instance.GetComponentsInChildren<Animator>(true)) animator.applyRootMotion = false;
                    var renderers = Visible(instance);
                    if (renderers.Length == 0) throw new InvalidOperationException(id + " has no visible renderer");
                    var bounds = BoundsOf(renderers);
                    float height = id.Contains("Cavalry") || id.Contains("Mounted") ? 1.95f :
                        id == "CatBolt" || id == "DogPup" || id == "Burrow" || id == "Turtle" ? 1.0f :
                        id == "DogBowwow" || id == "MoleRatKing" || id == "TitanTurtle" ? 1.6f : 1.3f;
                    var holder = new GameObject(id + "_Trial");
                    try
                    {
                        instance.transform.SetParent(holder.transform, true);
                        float scale = height / Mathf.Max(.01f, bounds.size.y);
                        instance.transform.localScale *= scale;
                        bounds = BoundsOf(Visible(instance));
                        instance.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                        string prefabPath = Output + "/Prefabs/" + id + ".prefab";
                        PrefabUtility.SaveAsPrefabAsset(holder, prefabPath);
                        var animations = DescribeAnimations(holder);
                        records.Add(new JObject {
                            ["id"] = id, ["source"] = path, ["prefab"] = prefabPath,
                            ["height"] = height, ["renderers"] = renderers.Length,
                            ["triangles"] = renderers.Sum(Triangles),
                            ["bones"] = renderers.OfType<SkinnedMeshRenderer>().Sum(s => s.bones.Length),
                            ["meshParts"] = new JArray(renderers.Select(MeshIdentity)),
                            ["materials"] = new JArray(renderers.SelectMany(r => r.sharedMaterials).Distinct().Select(m => m.name + ":" + m.shader.name)),
                            ["animations"] = animations,
                            ["sampledActions"] = new JObject(new[] { "idle", "attack", "walk" }.Select(action =>
                                new JProperty(action, PickClip(holder, holder.GetComponentInChildren<Animator>(true).runtimeAnimatorController.animationClips, action).name))),
                        });
                    }
                    finally { UnityEngine.Object.DestroyImmediate(holder); instance = null; }
                }
                finally { if (instance) UnityEngine.Object.DestroyImmediate(instance); }
            }
            AssetDatabase.SaveAssets();
            foreach (JObject row in records)
            {
                string id = (string)row["id"], prefab = (string)row["prefab"];
                CaptureOne(prefab, id, "idle", .18f);
                CaptureOne(prefab, id, "attack", .45f);
                CaptureOne(prefab, id, "walk", .35f);
            }
            if (comparisons)
            {
            CaptureComparison();
            CaptureGrowth("dog-growth", new[] { "DogPup", "DogBark", "DogBowwow" });
            CaptureGrowth("burrow-growth", new[] { "Burrow", "MoleRat", "MoleRatKing" });
            CaptureGrowth("elf-archer-growth", new[] { "ElfArcher", "ElfMountedArcher" });
            CaptureGrowth("elf-archer-identities", new[] { "ElfArcher", "ElfHighArcher" });
            CaptureGrowth("elf-knight-identities", new[] { "ElfSilverShield", "ElfShield", "ElfCavalry" });
            CaptureGrowth("elf-casters", new[] { "ElfHighMage", "ElfWoodMage" });
            CaptureGrowth("turtle-forms", new[] { "Turtle", "TitanTurtle" });
            const string existingArcher = "Assets/Package_Unit/Low/Base/Archer/Archer.prefab";
            CaptureOne(existingArcher, "ExistingHumanArcher", "idle", .18f);
            CaptureOne(existingArcher, "ExistingHumanArcher", "attack", .45f);
            CaptureOne(existingArcher, "ExistingHumanArcher", "walk", .35f);
            CaptureModels("human-archer-identities", new[] {
                "Assets/Package_Unit/Low/Base/Ranger/Ranger.prefab", existingArcher }, true);
            }
            var shaders = new JArray();
            foreach (string name in new[] { "Roco/Character", "Roco/CharacterCutout" })
            {
                var shader = Shader.Find(name);
                if (!shader) throw new InvalidOperationException("Shader missing: " + name);
                var messages = ShaderUtil.GetShaderMessages(shader);
                shaders.Add(new JObject { ["shader"] = name, ["supported"] = shader.isSupported,
                    ["messages"] = new JArray(messages.Select(m => m.severity + ":" + m.message)) });
                if (messages.Any(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error))
                    throw new InvalidOperationException("Shader compile errors: " + name);
            }
            File.WriteAllText(Report + "/unity/" + reportFile, new JObject {
                ["scope"] = "Isolated Unity URP Game-camera renders with shared courtyard geometry and battle light; not GameView, phone or normal recruitment validation",
                ["pipeline"] = GraphicsSettings.currentRenderPipeline ? GraphicsSettings.currentRenderPipeline.name : "BuiltIn",
                ["colorSpace"] = QualitySettings.activeColorSpace.ToString(),
                ["existingSourceComparisons"] = comparisons ? new JArray(new JObject {
                    ["id"] = "ExistingHumanArcher", ["source"] = "Assets/Package_Unit/Low/Base/Archer/Archer.prefab",
                    ["scope"] = "Existing authorized TinyHero archer, additional identity reserve; not new runtime integration",
                }) : new JArray(),
                ["samples"] = records, ["shaders"] = shaders, ["materialCount"] = Materials.Count,
            }.ToString());
            Debug.Log("Expansion render trials completed: " + records.Count);
        }

        private static Material ConvertMaterial(Material source)
        {
            if (!source) throw new InvalidOperationException("Missing source material");
            string asset = AssetDatabase.GetAssetPath(source);
            bool cutout = source.name.IndexOf("face", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (source.HasProperty("_Mode") && Mathf.Approximately(source.GetFloat("_Mode"), 1));
            string key = asset + ":" + cutout;
            if (Materials.TryGetValue(key, out var ready)) return ready;
            string shaderName = cutout ? "Roco/CharacterCutout" : "Roco/Character";
            var shader = Shader.Find(shaderName);
            if (!shader) throw new InvalidOperationException("Missing " + shaderName);
            string guid = AssetDatabase.AssetPathToGUID(asset);
            string filename = source.name.Replace('/', '_').Replace('\\', '_') + "_" + guid.Substring(0, 8) + (cutout ? "_Cutout" : "");
            string output = Output + "/Materials/" + filename + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(output);
            if (!material) { material = new Material(shader); AssetDatabase.CreateAsset(material, output); }
            material.shader = shader;
            string textureName = source.HasProperty("_MainTex") ? "_MainTex" : "_BaseMap";
            var texture = source.HasProperty(textureName) ? source.GetTexture(textureName) : null;
            if (!texture) throw new InvalidOperationException("Missing diffuse texture: " + asset);
            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", source.GetTextureScale(textureName));
            material.SetTextureOffset("_BaseMap", source.GetTextureOffset(textureName));
            material.SetColor("_BaseColor", source.HasProperty("_Color") ? source.GetColor("_Color") : Color.white);
            material.SetFloat("_DyeStrength", 0); material.SetFloat("_AOStrength", 0);
            material.SetFloat("_ToonLit", 1); material.SetFloat("_ToonMid", .64f); material.SetFloat("_ToonShadow", .32f);
            material.SetFloat("_AmbientStrength", .55f); material.SetFloat("_MaskMetallic", 0); material.SetFloat("_SpecialIntensity", 0);
            material.SetFloat("_OutlineUseSmoothNormal", 0); material.SetFloat("_OutlineWidthMode", 1); material.SetFloat("_OutlineWidth", .8f);
            material.SetFloat("_ReceiveShadows", 0); material.EnableKeyword("_RECEIVE_SHADOWS_OFF");
            if (cutout) { material.SetFloat("_Cutoff", .35f); material.SetFloat("_Cull", 0); }
            EditorUtility.SetDirty(material); Materials[key] = material;
            return material;
        }

        internal static Renderer[] Visible(GameObject root) => root.GetComponentsInChildren<Renderer>(true)
            .Where(r => r.enabled && r.gameObject.activeInHierarchy && !(r is ParticleSystemRenderer)).ToArray();
        internal static Bounds BoundsOf(Renderer[] renderers)
        {
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            return bounds;
        }
        private static int Triangles(Renderer renderer)
        {
            var mesh = renderer is SkinnedMeshRenderer s ? s.sharedMesh : renderer.GetComponent<MeshFilter>()?.sharedMesh;
            return mesh ? Enumerable.Range(0, mesh.subMeshCount).Sum(i => (int)mesh.GetIndexCount(i) / 3) : 0;
        }
        internal static string MeshIdentity(Renderer renderer)
        {
            var mesh = renderer is SkinnedMeshRenderer skin ? skin.sharedMesh : renderer.GetComponent<MeshFilter>()?.sharedMesh;
            if (!mesh) return renderer.name + ":no-mesh";
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(mesh, out string guid, out long fileId);
            return renderer.name + ":" + mesh.name + ":" + guid + ":" + fileId;
        }
        private static JArray DescribeAnimations(GameObject root)
        {
            var rows = new JArray();
            foreach (var animator in root.GetComponentsInChildren<Animator>(true))
                rows.Add(new JObject { ["node"] = animator.name, ["humanoid"] = animator.isHuman,
                    ["validAvatar"] = animator.avatar && animator.avatar.isValid,
                    ["clips"] = new JArray(animator.runtimeAnimatorController ? animator.runtimeAnimatorController.animationClips.Select(c => c.name).Distinct() : Array.Empty<string>()) });
            foreach (var animation in root.GetComponentsInChildren<Animation>(true))
                rows.Add(new JObject { ["legacyNode"] = animation.name, ["clips"] = new JArray(animation.Cast<AnimationState>().Select(a => a.name)) });
            return rows;
        }
        private static void Sample(GameObject root, string action, float fraction)
        {
            foreach (var animator in root.GetComponentsInChildren<Animator>(true))
            {
                if (!animator.runtimeAnimatorController) throw new InvalidOperationException(root.name + " animator has no controller");
                var clip = PickClip(root, animator.runtimeAnimatorController.animationClips, action);
                clip.SampleAnimation(animator.gameObject, Mathf.Clamp01(fraction) * clip.length);
            }
            foreach (var animation in root.GetComponentsInChildren<Animation>(true))
            {
                string key = action == "walk" ? "walk" : action;
                var state = animation.Cast<AnimationState>().FirstOrDefault(a => a.name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0);
                if (state != null) state.clip.SampleAnimation(animation.gameObject, state.length * fraction);
            }
        }
        private static AnimationClip PickClip(GameObject root, AnimationClip[] clips, string action)
        {
            var candidates = clips.Where(c => c && !c.name.Contains("W Root")).Distinct().ToArray();
            string[] keys = action == "attack" ?
                root.name.StartsWith("FishMerman") ? new[] { "Trident Projectile Attack" } :
                root.name.StartsWith("CatBolt") ? new[] { "Cast Spell" } : new[] { "attack", "shoot", "stab", "slash", "cast" } :
                action == "walk" ? new[] { "walk forward in place", "move forward in place", "fly forward in place", "walk", "run", "move", "fly" } : new[] { "idle" };
            var clip = keys.Select(k => candidates.FirstOrDefault(c => c.name.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)).FirstOrDefault(c => c);
            if (!clip) throw new InvalidOperationException(root.name + " has no " + action + " animation");
            return clip;
        }
        internal static PreviewRenderUtility Preview(bool courtyard)
        {
            var preview = new PreviewRenderUtility();
            // The project's outline Feature deliberately skips Preview cameras.
            // Render this isolated scene as Game type to exercise the existing Feature.
            preview.camera.cameraType = CameraType.Game;
            preview.lights[0].type = LightType.Directional;
            preview.lights[0].color = new Color(1f, .96f, .88f); preview.lights[0].intensity = 1.18f;
            preview.lights[0].transform.rotation = Quaternion.Euler(46f, -28f, 0f);
            preview.lights[1].intensity = 0;
            preview.ambientColor = new Color(.57f, .59f, .62f);
            preview.camera.clearFlags = CameraClearFlags.SolidColor;
            preview.camera.backgroundColor = new Color(.12f, .15f, .19f);
            preview.camera.orthographic = true; preview.camera.nearClipPlane = .01f; preview.camera.farClipPlane = 150f;
            if (courtyard)
            {
                var environment = new GameObject("TrialCourtyard");
                preview.AddSingleGO(environment); environment.AddComponent<CourtyardEnvironment>().Build();
            }
            return preview;
        }
        internal static void Save(PreviewRenderUtility preview, int width, int height, string path)
        {
            preview.BeginPreview(new Rect(0, 0, width, height), GUIStyle.none);
            preview.Render(true);
            var texture = preview.EndPreview();
            var previous = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                Graphics.Blit(texture, rt); RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
                File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt); UnityEngine.Object.DestroyImmediate(image); }
        }
        private static void CaptureOne(string prefabPath, string id, string action, float fraction)
        {
            var preview = Preview(true);
            try
            {
                var instance = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
                preview.AddSingleGO(instance); Sample(instance, action, fraction);
                instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                var bounds = BoundsOf(Visible(instance));
                var target = new Vector3(0, bounds.size.y * .53f, 0);
                preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .72f, bounds.size.x * .72f);
                preview.camera.transform.position = target + new Vector3(.25f, .58f, -1).normalized * 3.4f;
                preview.camera.transform.LookAt(target);
                Save(preview, 640, 768, Report + "/unity/" + id + "-" + action + ".png");
            }
            finally { preview.Cleanup(); }
        }
        private static void CaptureComparison()
        {
            var preview = Preview(true);
            try
            {
                string[] paths = { "Assets/Package_Unit/Low/Base/Knight/Knight.prefab", Output + "/Prefabs/ElfShield.prefab", Output + "/Prefabs/ElfCavalry.prefab" };
                for (int i = 0; i < paths.Length; i++)
                {
                    var instance = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]));
                    preview.AddSingleGO(instance); Sample(instance, "idle", .18f);
                    var bounds = BoundsOf(Visible(instance));
                    instance.transform.localScale *= (i == 2 ? 1.95f : 1.3f) / Mathf.Max(.01f, bounds.size.y);
                    bounds = BoundsOf(Visible(instance));
                    instance.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    instance.transform.position += new Vector3((i - 1) * 2.0f, 0, 0);
                    instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                }
                var target = new Vector3(0, .8f, 0);
                preview.camera.orthographicSize = 1.9f;
                preview.camera.transform.position = target + new Vector3(.05f, .58f, -1).normalized * 3.4f;
                preview.camera.transform.LookAt(target);
                Save(preview, 1440, 810, Report + "/unity/knight-comparison.png");
            }
            finally { preview.Cleanup(); }
        }
        private static void CaptureGrowth(string name, string[] ids)
        {
            CaptureModels(name, ids.Select(id => Output + "/Prefabs/" + id + ".prefab").ToArray());
        }
        private static void CaptureModels(string name, string[] paths, bool normalizeHeight = false)
        {
            var preview = Preview(true);
            try
            {
                for (int i = 0; i < paths.Length; i++)
                {
                    var instance = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]));
                    preview.AddSingleGO(instance); Sample(instance, "idle", .18f);
                    if (normalizeHeight)
                    {
                        var bounds = BoundsOf(Visible(instance));
                        instance.transform.localScale *= 1.3f / Mathf.Max(.01f, bounds.size.y);
                        bounds = BoundsOf(Visible(instance));
                        instance.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    }
                    instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                    instance.transform.position += new Vector3((i - (paths.Length - 1) * .5f) * 2.5f, 0, 0);
                }
                var target = new Vector3(0, .85f, 0);
                preview.camera.orthographicSize = 2.0f;
                preview.camera.transform.position = target + new Vector3(.05f, .5f, -1).normalized * 3.4f;
                preview.camera.transform.LookAt(target);
                Save(preview, 1440, 810, Report + "/unity/" + name + ".png");
            }
            finally { preview.Cleanup(); }
        }
    }
}
