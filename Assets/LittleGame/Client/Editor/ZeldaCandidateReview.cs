using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    internal static class ZeldaCandidateReview
    {
        private const string Source = "Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Zelda";
        private const string Report = "Reports/Design/20261201-zelda-candidates";
        private static readonly string[] Names = { "TemplarSK", "HeavyKnightSK", "WarriorSK", "WizardSK", "BattleMageSK" };
        private const string Output = "Assets/LittleGame/Art/ZeldaCandidateTrials";

        [MenuItem("Little Game/Characters/Build Zelda Candidate Trials")]
        internal static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            Directory.CreateDirectory(Report);
            Directory.CreateDirectory(Output + "/Materials");
            Directory.CreateDirectory(Output + "/Prefabs");
            Directory.CreateDirectory(Output + "/Animations");
            Directory.CreateDirectory(Output + "/Meshes");
            var rows = new JArray();
            for (int i = 0; i < Names.Length; i++)
            {
                string id = "H0" + (i + 5), path = Source + "/Model/" + Names[i] + ".FBX";
                string style = i >= 3 ? "MagicWand" : "SwordShield";
                var clips = new[] { LoadClip("Idle_" + style + "Anim"), LoadClip("Walk_" + style + "Anim"),
                    LoadClip((i >= 3 ? "Attack01_" : "NormalAttack01_") + style + "Anim") };
                foreach (string palette in i == 0 || i == 4 ? new[] { "Ally", "PolyArt", "FaceReadable" } : new[] { "Ally", "PolyArt" })
                {
                    var root = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                    GameObject holder = null;
                    try
                    {
                        root.name = id;
                        // 模型GO与动作root都有-90度。保留动作根，撤去试样外层的重复轴转换。
                        root.transform.localRotation = Quaternion.identity;
                        var material = Material(palette);
                        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                            renderer.sharedMaterials = renderer.sharedMaterials.Select(m => material).ToArray();
                        int faceTriangles = palette == "FaceReadable" ? FaceMaterial(root, id, material) : 0;
                        Equip(root, i, material);
                        clips[0].SampleAnimation(root, 0);
                        holder = new GameObject(id + "_Candidate");
                        root.transform.SetParent(holder.transform, false);
                        var body = root.GetComponentsInChildren<Renderer>().Where(r => !IsEquipment(r.transform)).ToArray();
                        var bounds = ExpansionCharacterTrials.BoundsOf(body);
                        root.transform.localScale *= 1.3f / bounds.size.y;
                        bounds = ExpansionCharacterTrials.BoundsOf(body);
                        root.transform.localPosition -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                        var controllerPath = Output + "/Animations/" + id + ".controller";
                        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
                        if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                        var machine = controller.layers[0].stateMachine;
                        foreach (var state in machine.states) machine.RemoveState(state.state);
                        for (int j = 0; j < clips.Length; j++)
                        {
                            var state = machine.AddState(new[] { "Idle", "Walk", "Attack" }[j]); state.motion = clips[j];
                            if (j == 0) machine.defaultState = state;
                        }
                        var animator = root.GetComponent<Animator>();
                        if (!animator) animator = root.AddComponent<Animator>();
                        string avatarPath = Output + "/Animations/" + id + ".asset";
                        var avatar = AvatarBuilder.BuildGenericAvatar(root, "root");
                        avatar.name = id;
                        if (!avatar.isValid) throw new InvalidOperationException("Invalid derived Generic avatar: " + id);
                        var previous = AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath);
                        if (previous) { EditorUtility.CopySerialized(avatar, previous); UnityEngine.Object.DestroyImmediate(avatar); avatar = previous; }
                        else AssetDatabase.CreateAsset(avatar, avatarPath);
                        animator.avatar = avatar;
                        animator.runtimeAnimatorController = controller; animator.applyRootMotion = false;
                        string prefab = Output + "/Prefabs/" + id + "-" + palette + ".prefab";
                        PrefabUtility.SaveAsPrefabAsset(holder, prefab);
                        foreach (string action in new[] { "Idle", "Walk", "Attack" })
                        {
                            int index = Array.IndexOf(new[] { "Idle", "Walk", "Attack" }, action);
                            Capture(prefab, id + "-" + palette + "-" + action, clips[index], action == "Attack" ? .45f : .25f);
                        }
                        if (i == 0)
                            foreach (float yaw in new[] { 0f, 90f, 270f }) Capture(prefab, id + "-" + palette + "-yaw" + yaw, clips[0], .25f, yaw);
                        rows.Add(new JObject { ["id"] = id, ["source"] = path, ["palette"] = palette,
                            ["prefab"] = prefab, ["modelOuterRotation"] = "identity; action root retains original -90 X",
                            ["derivedAvatarValid"] = avatar.isValid, ["derivedAvatarHuman"] = avatar.isHuman,
                            ["faceMaterialTriangles"] = faceTriangles,
                            ["clips"] = new JArray(clips.Select(c => AssetDatabase.GetAssetPath(c))),
                            ["missingBindings"] = new JArray(clips.Select(c => AnimationUtility.GetCurveBindings(c).Count(b => !string.IsNullOrEmpty(b.path) && root.transform.Find(b.path) == null))),
                            ["equipment"] = new JArray(root.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Equipped_")).Select(t => AnimationUtility.CalculateTransformPath(t, root.transform))),
                            ["fullAnimationAcceptance"] = false, ["runtimeIntegrated"] = false });
                    }
                    finally { if (holder) UnityEngine.Object.DestroyImmediate(holder); else UnityEngine.Object.DestroyImmediate(root); }
                }
            }
            AssetDatabase.SaveAssets();
            File.WriteAllText(Report + "/trials.json", rows.ToString());
        }

        private static AnimationClip LoadClip(string name) => AssetDatabase.LoadAllAssetsAtPath(Source + "/Animation/" + name + ".fbx")
            .OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview__"));

        private static Material Material(string palette)
        {
            if (palette == "FaceReadable") palette = "PolyArt";
            string path = Output + "/Materials/" + palette + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material) { material = new Material(Shader.Find("Roco/Character")); AssetDatabase.CreateAsset(material, path); }
            string texturePath = palette == "Ally" ?
                "Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Characters/000_Texture&Material/Texture_Character_Ally.png" : Source + "/Mapping/PolyArtTex.TGA";
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_DyeStrength", 0); material.SetFloat("_AOStrength", 0);
            material.SetFloat("_ToonLit", 1); material.SetFloat("_ToonMid", .64f);
            material.SetFloat("_ToonShadow", .32f);
            material.SetFloat("_AmbientStrength", .55f); material.SetFloat("_OutlineUseSmoothNormal", 0);
            material.SetFloat("_OutlineWidth", .8f); material.SetFloat("_ReceiveShadows", 0); material.EnableKeyword("_RECEIVE_SHADOWS_OFF");
            EditorUtility.SetDirty(material); return material;
        }

        // 可选可读性配色：只将原头部皮肤三角形拆为材质槽，几何/UV/骨权重不变。
        // 使用原色板另一个暖棕色格，不重画贴图、不改头发/眼睛或封闭头盔。
        private static int FaceMaterial(GameObject root, string id, Material body)
        {
            var skin = root.GetComponentInChildren<SkinnedMeshRenderer>();
            var source = skin.sharedMesh; var mesh = UnityEngine.Object.Instantiate(source);
            mesh.name = id + "-FaceReadable";
            var uv = source.uv; var weights = source.boneWeights;
            bool Selected(int vertex)
            {
                var coord = uv[vertex];
                if (coord.x < .125f || coord.x >= .25f || coord.y < .625f || coord.y >= .75f) return false;
                var w = weights[vertex]; float head = 0;
                if (skin.bones[w.boneIndex0].name == "head") head += w.weight0;
                if (skin.bones[w.boneIndex1].name == "head") head += w.weight1;
                if (skin.bones[w.boneIndex2].name == "head") head += w.weight2;
                if (skin.bones[w.boneIndex3].name == "head") head += w.weight3;
                return head > .7f;
            }
            int count = source.subMeshCount; var face = new List<int>();
            mesh.subMeshCount = count + 1;
            for (int sub = 0; sub < count; sub++)
            {
                var rest = new List<int>(); var tris = source.GetTriangles(sub);
                for (int t = 0; t < tris.Length; t += 3)
                {
                    var list = Selected(tris[t]) && Selected(tris[t+1]) && Selected(tris[t+2]) ? face : rest;
                    list.Add(tris[t]); list.Add(tris[t+1]); list.Add(tris[t+2]);
                }
                mesh.SetTriangles(rest, sub, false);
            }
            if (face.Count == 0) throw new InvalidOperationException("No isolated face triangles: " + id);
            mesh.SetTriangles(face, count, false);
            string path = Output + "/Meshes/" + id + "-FaceReadable.asset";
            var previous = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (previous) { EditorUtility.CopySerialized(mesh, previous); UnityEngine.Object.DestroyImmediate(mesh); mesh = previous; }
            else AssetDatabase.CreateAsset(mesh, path);
            skin.sharedMesh = mesh;
            string matPath = Output + "/Materials/FaceWarmBrown.mat";
            var faceMaterial = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!faceMaterial) { faceMaterial = new Material(body); AssetDatabase.CreateAsset(faceMaterial, matPath); }
            faceMaterial.SetTextureOffset("_BaseMap", new Vector2(.125f, .25f));
            skin.sharedMaterials = Enumerable.Repeat(body, count).Append(faceMaterial).ToArray();
            EditorUtility.SetDirty(faceMaterial);
            return face.Count / 3;
        }

        private static void Equip(GameObject root, int index, Material material)
        {
            string[] weapons = index < 2 ? new[] { "Sword0" + (index + 1) + "SM:weaponShield_r", "Shield0" + (index + 1) + "SM:weaponShield_l" } :
                index == 2 ? new[] { "Axe01SM:weaponShield_r" } : new[] { "Wand0" + (index - 2) + "SM:weaponShield_r" };
            foreach (string item in weapons)
            {
                var pair = item.Split(':');
                var slot = root.GetComponentsInChildren<Transform>().Single(t => t.name == pair[1]);
                var go = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Source + "/Weapons/" + pair[0] + ".FBX"), slot);
                go.name = "Equipped_" + pair[0]; go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity; go.transform.localScale = Vector3.one;
                if (pair[0].StartsWith("Shield")) go.transform.localRotation = Quaternion.Euler(90, 0, 0);
                foreach (var node in go.GetComponentsInChildren<Transform>(true).Reverse().ToArray())
                    if (node.name.StartsWith("UCX_") || node.name.StartsWith("UBX_")) UnityEngine.Object.DestroyImmediate(node.gameObject);
                foreach (var renderer in go.GetComponentsInChildren<Renderer>()) renderer.sharedMaterials = new[] { material };
            }
        }

        private static bool IsEquipment(Transform node)
        {
            for (var t = node; t; t = t.parent) if (t.name.StartsWith("Equipped_")) return true;
            return false;
        }

        [MenuItem("Little Game/Characters/Validate Zelda Candidate Playback")]
        internal static void ValidatePlayback()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            var records = new JArray();
            for (int i = 0; i < Names.Length; i++)
            {
                string id = "H0" + (i + 5), palette = i == 0 || i == 4 ? "FaceReadable" : i == 3 ? "Ally" : "PolyArt";
                var preview = ExpansionCharacterTrials.Preview(true);
                try
                {
                    string prefab = Output + "/Prefabs/" + id + "-" + palette + ".prefab";
                    var holder = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefab));
                    preview.AddSingleGO(holder); holder.transform.rotation = Quaternion.Euler(0, 180, 0);
                    var root = holder.transform.GetChild(0);
                    var animator = root.GetComponent<Animator>();
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    foreach (var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>()) skin.updateWhenOffscreen = true;
                    var head = root.GetComponentsInChildren<Transform>().Single(t => t.name == "head");
                    var left = root.GetComponentsInChildren<Transform>().Single(t => t.name == "foot_l");
                    var right = root.GetComponentsInChildren<Transform>().Single(t => t.name == "foot_r");
                    var outerPosition = root.localPosition;
                    var rows = new JArray();
                    foreach (string action in new[] { "Walk", "Attack" })
                    {
                        animator.Rebind(); animator.Update(0); animator.Play(action, 0, 0); animator.Update(0);
                        for (int frame = 0; frame <= 6; frame++)
                        {
                            if (frame > 0) animator.Update(.1f);
                            float uprightHeight = head.position.y - (left.position.y + right.position.y) * .5f;
                            rows.Add(new JObject { ["action"] = action, ["time"] = frame * .1f,
                                ["uprightHeight"] = uprightHeight, ["upright"] = uprightHeight > .5f,
                                ["outerPositionDelta"] = Vector3.Distance(outerPosition, root.localPosition),
                                ["pose"] = string.Join("|", root.GetComponentsInChildren<Transform>().Select(t => t.localRotation.ToString("R"))) });
                            if (frame % 2 != 0) continue;
                            var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(holder));
                            preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .72f, bounds.size.x * .72f);
                            preview.camera.transform.position = bounds.center + new Vector3(.25f, .4f, -1).normalized * 3.4f;
                            preview.camera.transform.LookAt(bounds.center);
                            ExpansionCharacterTrials.Save(preview, 640, 768, Report + "/" + id + "-playback-" + action + "-" + frame + ".png");
                        }
                    }
                    var mesh = root.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh;
                    var original = AssetDatabase.LoadAssetAtPath<GameObject>(Source + "/Model/" + Names[i] + ".FBX").GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh;
                    records.Add(new JObject { ["id"] = id, ["prefab"] = prefab, ["palette"] = palette,
                        ["method"] = "Isolated Animator.Update in 0.1s steps, 0..0.6s per state; not normal gameplay or complete clip acceptance",
                        ["derivedAvatarValid"] = animator.avatar.isValid, ["derivedAvatarHuman"] = animator.avatar.isHuman,
                        ["allUpright"] = rows.All(r => (bool)r["upright"]),
                        ["outerRootStable"] = rows.All(r => (float)r["outerPositionDelta"] < .00001f),
                        ["walkDistinctPoses"] = rows.Where(r => (string)r["action"] == "Walk").Select(r => (string)r["pose"]).Distinct().Count(),
                        ["attackDistinctPoses"] = rows.Where(r => (string)r["action"] == "Attack").Select(r => (string)r["pose"]).Distinct().Count(),
                        ["vertexPositionsPreserved"] = mesh.vertices.SequenceEqual(original.vertices),
                        ["uvPreserved"] = mesh.uv.SequenceEqual(original.uv),
                        ["weightsPreserved"] = mesh.boneWeights.SequenceEqual(original.boneWeights),
                        ["bindposesPreserved"] = mesh.bindposes.SequenceEqual(original.bindposes),
                        ["triangleIndicesPreserved"] = mesh.triangles.OrderBy(t => t).SequenceEqual(original.triangles.OrderBy(t => t)),
                        ["collisionProxyRenderers"] = root.GetComponentsInChildren<Renderer>(true).Count(r => r.name.StartsWith("UCX_") || r.name.StartsWith("UBX_")),
                        ["frames"] = rows });
                }
                finally { preview.Cleanup(); }
            }
            File.WriteAllText(Report + "/playback-validation.json", records.ToString());
        }

        private static void Capture(string prefab, string filename, AnimationClip clip, float fraction, float yaw = 180)
        {
            var preview = ExpansionCharacterTrials.Preview(true);
            try
            {
                var holder = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefab));
                preview.AddSingleGO(holder); var root = holder.transform.GetChild(0);
                clip.SampleAnimation(root.gameObject, clip.length * fraction);
                holder.transform.rotation = Quaternion.Euler(0, yaw, 0);
                var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(holder));
                preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .72f, bounds.size.x * .72f);
                preview.camera.transform.position = bounds.center + new Vector3(.25f, .4f, -1).normalized * 3.4f;
                preview.camera.transform.LookAt(bounds.center);
                ExpansionCharacterTrials.Save(preview, 640, 768, Report + "/" + filename + ".png");
            }
            finally { preview.Cleanup(); }
        }

        [MenuItem("Little Game/Characters/Probe Zelda Candidate Rigs")]
        internal static void Probe()
        {
            Directory.CreateDirectory(Report);
            var rows = new JArray();
            for (int i = 0; i < Names.Length; i++)
            {
                string path = Source + "/Model/" + Names[i] + ".FBX";
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var root = UnityEngine.Object.Instantiate(model);
                try
                {
                    string clipPath = Source + "/Animation/Idle_" + (i >= 3 ? "MagicWand" : "SwordShield") + "Anim.fbx";
                    var clip = AssetDatabase.LoadAllAssetsAtPath(clipPath).OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview__"));
                    var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                    var before = Transforms(root);
                    var bindings = AnimationUtility.GetCurveBindings(clip);
                    var skin = root.GetComponentInChildren<SkinnedMeshRenderer>();
                    var mesh = skin.sharedMesh;
                    var weights = mesh.boneWeights;
                    var uvs = mesh.uv;
                    var headUvs = new JArray();
                    for (int v = 0; v < weights.Length; v++)
                    {
                        var weight = weights[v];
                        float headWeight = 0;
                        int[] indices = { weight.boneIndex0, weight.boneIndex1, weight.boneIndex2, weight.boneIndex3 };
                        float[] values = { weight.weight0, weight.weight1, weight.weight2, weight.weight3 };
                        for (int w = 0; w < 4; w++) if (skin.bones[indices[w]].name == "head") headWeight += values[w];
                        if (headWeight > .7f) headUvs.Add(new JObject { ["u"] = uvs[v].x, ["v"] = uvs[v].y });
                    }
                    clip.SampleAnimation(root, clip.length * .25f);
                    rows.Add(new JObject { ["id"] = "H0" + (i + 5), ["model"] = path, ["clip"] = clipPath,
                        ["rig"] = importer.animationType.ToString(), ["avatarSetup"] = importer.avatarSetup.ToString(),
                        ["before"] = before, ["after"] = Transforms(root),
                        ["headVertexUvs"] = headUvs,
                        ["bindings"] = new JArray(bindings.Select(b => new JObject { ["path"] = b.path, ["property"] = b.propertyName,
                            ["found"] = string.IsNullOrEmpty(b.path) || root.transform.Find(b.path) != null,
                            ["value"] = AnimationUtility.GetEditorCurve(clip, b).Evaluate(0) })) });
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            File.WriteAllText(Report + "/rig-probe.json", rows.ToString());
        }

        private static JArray Transforms(GameObject root) => new JArray(root.GetComponentsInChildren<Transform>(true)
            .Where(t => t == root.transform || t.name == "root" || t.name == "pelvis" || t.name.StartsWith("weapon"))
            .Select(t => new JObject { ["name"] = t.name, ["path"] = AnimationUtility.CalculateTransformPath(t, root.transform),
                ["position"] = t.localPosition.ToString("R"), ["rotation"] = t.localEulerAngles.ToString("R"), ["scale"] = t.localScale.ToString("R") }));
    }
}
