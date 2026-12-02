using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using KabuUnityMcp.Editor.Extensions;

namespace LittleGame.Client.Editor
{
    internal static class FullRosterContinuationReview
    {
        [MenuItem("Little Game/Skills/Inspect Bone Guard Geometry")]
        private static void InspectBoneGuardGeometry()
        {
            var rows = new JArray();
            foreach (string path in new[] { "Assets/LittleGame/Art/LocalRosterTrials/Prefabs/U05.prefab",
                "Assets/Package_Unit/Low/Base/Candidate_U05/Candidate_U05.prefab" })
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    var mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                    if (!mesh) continue;
                    rows.Add(new JObject { ["asset"] = path, ["renderer"] = r.name, ["vertices"] = mesh.vertexCount,
                        ["bounds"] = mesh.bounds.ToString("F4"), ["uvCount"] = mesh.uv.Length, ["colors"] = mesh.colors.Length,
                        ["meshPath"] = AssetDatabase.GetAssetPath(mesh) });
                }
            }
            File.WriteAllText(FullRosterSkillProduction.Report + "/bone-guard-geometry.json", rows.ToString());
        }

        [MenuItem("Little Game/Skills/Correct Orc Source Palette")]
        private static void CorrectOrcPalette()
        {
            const string path = "Assets/Package_Unit/Low/Base/Candidate_O02/Candidate_O02.prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                // 两份 FBX 都明确引用 Texture_Character_Ally，而旧 prefab 的 orc_mat 对应另一版 UV。
                var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/LittleGame/Art/LocalRosterTrials/Materials/ffe382140d611ae0150cde5081658024.mat");
                if (!material || !material.GetTexture("_BaseMap")) throw new InvalidOperationException("Missing source palette");
                foreach (var r in root.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = new[] { material };
                var trialSword = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Equipped_SourceSword");
                if (trialSword) trialSword.localRotation = Quaternion.identity;
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        [MenuItem("Little Game/Skills/Inspect Preserved Skill Buffer")]
        private static void InspectBuffer()
        {
            var w = Resources.FindObjectsOfTypeAll<EditorWindow>().First(x => x.GetType().Name == "EditorTimeLine");
            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            object[] args = { null };
            w.GetType().GetMethod("TrySerializeCurrentTimeline", flags).Invoke(w, args);
            File.WriteAllText(FullRosterSkillProduction.Report + "/preserved-current-skill.json", (string)args[0]);
            File.WriteAllText(FullRosterSkillProduction.Report + "/preserved-saved-skill.json", (string)w.GetType().GetField("savedTimelineJsonSnapshot", flags).GetValue(w) ?? "null");
        }

        [MenuItem("Little Game/Skills/Recover Unchanged Skill Baseline")]
        private static void RecoverUnchangedBaseline()
        {
            var w = Resources.FindObjectsOfTypeAll<EditorWindow>().First(x => x.GetType().Name == "EditorTimeLine");
            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            object[] args = { null };
            w.GetType().GetMethod("TrySerializeCurrentTimeline", flags).Invoke(w, args);
            string path = (string)w.GetType().GetProperty("CurrentTimelineFilePath").GetValue(w);
            var disk = TimelineJsonUtil.ToJson(TimelineJsonUtil.FromJson(File.ReadAllText(path)), true);
            if (!JToken.DeepEquals(JToken.Parse((string)args[0]), JToken.Parse(disk)))
                throw new InvalidOperationException("Buffer differs from file; preserve user changes");
            // 仅修复基线；内容与文件相等才允许，绝不覆盖缓冲区或资源。
            w.GetType().GetMethod("CaptureSavedSnapshot", flags).Invoke(w, null);
        }
        [MenuItem("Little Game/Skills/Remove Verified Unbound Draft Curves")]
        private static void RepairCurves()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            var results = new JArray();
            foreach (var pair in new[] { ("B02", "DaggerMesh"), ("B06", "Dummy001"), ("B07", "RigLArmIKTarget") })
            {
                string prefab = "Assets/Package_Unit/Low/Base/Candidate_" + pair.Item1 + "/Candidate_" + pair.Item1 + ".prefab";
                var root = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefab));
                try
                {
                    var animator = root.GetComponentInChildren<Animator>(true);
                    foreach (var clip in animator.runtimeAnimatorController.animationClips)
                    {
                        var bindings = AnimationUtility.GetCurveBindings(clip).Where(b => b.path == pair.Item2).ToArray();
                        if (bindings.Length == 0) continue;
                        if (animator.transform.Find(pair.Item2)) throw new InvalidOperationException("Path now exists; inspect before repair");
                        if (bindings.Any(b => b.type != typeof(Transform))) throw new InvalidOperationException("Unexpected binding type");
                        string backup = FullRosterSkillProduction.Report + "/preserved-curves/" + Path.GetFileName(AssetDatabase.GetAssetPath(clip));
                        Directory.CreateDirectory(Path.GetDirectoryName(backup));
                        if (!File.Exists(backup)) File.Copy(AssetDatabase.GetAssetPath(clip), backup);
                        var derived = UnityEngine.Object.Instantiate(clip);
                        try
                        {
                            foreach (var b in bindings) AnimationUtility.SetEditorCurve(derived, b, null);
                            // 比较整个动作的实际蒙皮顶点，不能用清空告警代替保持现有姿态。
                            float delta = 0;
                            for (int i = 0; i <= 30; i++)
                            {
                                float time = clip.length * i / 30;
                                clip.SampleAnimation(animator.gameObject, time); var before = Vertices(root);
                                derived.SampleAnimation(animator.gameObject, time); var after = Vertices(root);
                                if (before.Length != after.Length) throw new InvalidOperationException("Vertex count changed");
                                for (int v = 0; v < before.Length; v++) delta = Mathf.Max(delta, Vector3.Distance(before[v], after[v]));
                            }
                            if (delta > .000001f) throw new InvalidOperationException("Repair changed visible mesh: " + delta);
                            foreach (var b in bindings) AnimationUtility.SetEditorCurve(clip, b, null);
                            EditorUtility.SetDirty(clip);
                            results.Add(new JObject { ["id"] = pair.Item1, ["clip"] = clip.name, ["path"] = pair.Item2,
                                ["removedTransformChannels"] = bindings.Length, ["fullClipSamples"] = 31, ["maxWorldVertexDelta"] = delta,
                                ["reason"] = "Source clip targets absent transform; no runtime constraint component; derived draft only, original preserved", ["backup"] = backup });
                        }
                        finally { UnityEngine.Object.DestroyImmediate(derived); }
                    }
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            AssetDatabase.SaveAssets();
            File.WriteAllText(FullRosterSkillProduction.Report + "/curve-repair.json", results.ToString());
        }

        private static Vector3[] Vertices(GameObject root)
        {
            var vertices = new System.Collections.Generic.List<Vector3>();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mesh = new Mesh();
                try
                {
                    if (r is SkinnedMeshRenderer skin) skin.BakeMesh(mesh);
                    else if (r.GetComponent<MeshFilter>() is MeshFilter filter && filter.sharedMesh) mesh.vertices = filter.sharedMesh.vertices;
                    vertices.AddRange(mesh.vertices.Select(v => r.transform.TransformPoint(v)));
                }
                finally { UnityEngine.Object.DestroyImmediate(mesh); }
            }
            return vertices.ToArray();
        }

        [MenuItem("Little Game/Skills/Inspect Orc Weapon Source")]
        private static void InspectWeapon()
        {
            const string path = "Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Characters/012_Orc_Berserker/Models/sword_orc_warrior_new.FBX";
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var rows = new JArray(root.GetComponentsInChildren<Renderer>(true).Select(r => new JObject {
                ["name"] = r.name, ["position"] = r.transform.localPosition.ToString("F4"),
                ["rotation"] = r.transform.localEulerAngles.ToString("F4"), ["scale"] = r.transform.localScale.ToString("F4"),
                ["mesh"] = r is SkinnedMeshRenderer s ? s.sharedMesh?.name : r.GetComponent<MeshFilter>()?.sharedMesh?.name,
                ["bones"] = new JArray(r is SkinnedMeshRenderer sk ? sk.bones.Select(b => b ? b.name : "NULL") : Array.Empty<string>()),
                ["parent"] = r.transform.parent?.name }));
            File.WriteAllText(FullRosterSkillProduction.Report + "/orc-weapon-source.json", rows.ToString());
        }

        [MenuItem("Little Game/Skills/Assemble Orc Source Sword Trial")]
        private static void AssembleSwordTrial()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            const string sourcePath = "Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Characters/012_Orc_Berserker/Models/sword_orc_warrior_new.FBX";
            const string path = "Assets/Package_Unit/Low/Base/Candidate_O02/Candidate_O02.prefab";
            string backup = FullRosterSkillProduction.Report + "/preserved-assembly/Candidate_O02.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            if (!File.Exists(backup)) File.Copy(path, backup);
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (root.GetComponentsInChildren<Transform>(true).Any(t => t.name == "Equipped_SourceSword")) return;
                var animator = root.GetComponent<UnitMono>().Animator;
                var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                if (!hand) throw new InvalidOperationException("No right hand");
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
                var mesh = source.GetComponentInChildren<MeshFilter>().sharedMesh;
                var bounds = mesh.bounds;
                int axis = bounds.size.x > bounds.size.y ? 0 : 1;
                if (bounds.size.z > bounds.size[axis]) axis = 2;
                var direction = Vector3.zero; direction[axis] = 1;
                // 仅派生试样重设握柄原点；原 FBX 网格与绑定不改。
                var derived = UnityEngine.Object.Instantiate(mesh); derived.name = "O02_SourceSword_GripTrial";
                var grip = bounds.center; grip[axis] = bounds.min[axis] + bounds.size[axis] * .18f;
                var rotation = Quaternion.FromToRotation(direction, Vector3.up);
                derived.vertices = mesh.vertices.Select(v => rotation * (v - grip)).ToArray();
                derived.normals = mesh.normals.Select(n => rotation * n).ToArray();
                derived.RecalculateBounds();
                const string meshPath = "Assets/LittleGame/Art/SkillProduction/O02_SourceSword_GripTrial.asset";
                if (File.Exists(meshPath)) { UnityEngine.Object.DestroyImmediate(derived); derived = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath); }
                else AssetDatabase.CreateAsset(derived, meshPath);
                var weapon = new GameObject("Equipped_SourceSword"); weapon.transform.SetParent(hand, false);
                weapon.transform.localRotation = Quaternion.Euler(0, 0, 90);
                weapon.transform.localScale = Vector3.one * (.82f / Mathf.Max(.001f, derived.bounds.size.y * hand.lossyScale.x));
                weapon.AddComponent<MeshFilter>().sharedMesh = derived;
                weapon.AddComponent<MeshRenderer>().sharedMaterials = root.GetComponentsInChildren<SkinnedMeshRenderer>().First().sharedMaterials;
                PrefabUtility.SaveAsPrefabAsset(root, path);
                File.WriteAllText(FullRosterSkillProduction.Report + "/orc-sword-trial.json", new JObject {
                    ["source"] = sourcePath, ["backup"] = backup, ["meshAxis"] = axis, ["sourceBounds"] = bounds.ToString("F4"),
                    ["grip"] = grip.ToString("F4"), ["status"] = "trial_requires_visual_and_grip_review", ["hand"] = hand.name }.ToString());
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Little Game/Skills/Capture Full Roster Workbench")]
        private static void CaptureWorkbench()
        {
            var window = EditorWindow.GetWindow<SkillProductionWindow>("角色技能生产台");
            window.Focus(); window.Repaint();
            double due = EditorApplication.timeSinceStartup + 1;
            EditorApplication.CallbackFunction capture = null;
            capture = () =>
            {
                if (EditorApplication.timeSinceStartup < due) return;
                EditorApplication.update -= capture;
                var rect = window.position;
                float scale = EditorGUIUtility.pixelsPerPoint;
                int w = (int)(rect.width * scale), h = (int)(rect.height * scale);
                var texture = new Texture2D(w, h, TextureFormat.RGB24, false);
                try
                {
                    texture.SetPixels(UnityEditorInternal.InternalEditorUtility.ReadScreenPixel(rect.position * scale, w, h));
                    texture.Apply();
                    File.WriteAllBytes(FullRosterSkillProduction.Report + "/workbench-window.png", texture.EncodeToPNG());
                }
                finally { UnityEngine.Object.DestroyImmediate(texture); }
            };
            EditorApplication.update += capture;
        }

        [MenuItem("Little Game/Skills/Check Full Roster Workbench Search")]
        private static void CheckSearch()
        {
            var rows = new JArray();
            foreach (string query in new[] { "", "h05", "U05", "赤蔷", "O02", "__no_such_role__" })
            {
                var entries = SkillProductionWindow.ReadEntries(query, out int total, out int ready);
                rows.Add(new JObject { ["query"] = query, ["total"] = total, ["ready"] = ready, ["slots"] = entries.Count,
                    ["roles"] = new JArray(entries.OfType<JObject>().Select(e => (string)e["heroId"]).Distinct()) });
            }
            File.WriteAllText(FullRosterSkillProduction.Report + "/workbench-search.json", rows.ToString());
            EditorWindow.GetWindow<SkillProductionWindow>("角色技能生产台").Show();
        }

        [MenuItem("Little Game/Skills/Inspect Full Roster Assembly")]
        private static void Inspect()
        {
            var rows = new JArray();
            var manifest = JArray.Parse(File.ReadAllText(FullRosterSkillProduction.Report + "/manifest.json"));
            foreach (JObject row in manifest)
            {
                string id = (string)row["id"];
                if (!new[] { "B02", "B06", "B07", "U05", "O02", "H05", "H09" }.Contains(id)) continue;
                string path = "Assets/Package_Unit/Low/Base/" + row["address"] + ".prefab";
                foreach (string asset in new[] { path, (string)row["sourcePrefab"] })
                {
                    var root = AssetDatabase.LoadAssetAtPath<GameObject>(asset);
                    var animator = root.GetComponentInChildren<Animator>(true);
                    var record = new JObject { ["id"] = id, ["asset"] = asset };
                    rows.Add(record);
                    record["renderers"] = new JArray(root.GetComponentsInChildren<Renderer>(true).Select(r => new JObject {
                        ["name"] = r.name, ["path"] = AnimationUtility.CalculateTransformPath(r.transform, root.transform),
                        ["mesh"] = r is SkinnedMeshRenderer s ? s.sharedMesh?.name : r.GetComponent<MeshFilter>()?.sharedMesh?.name,
                        ["materials"] = new JArray(r.sharedMaterials.Select(m => m ? new JObject {
                            ["asset"] = AssetDatabase.GetAssetPath(m), ["shader"] = m.shader.name,
                            ["textures"] = new JArray(m.GetTexturePropertyNames().Select(p => p + ":" + AssetDatabase.GetAssetPath(m.GetTexture(p)))) } : null)),
                        ["bones"] = new JArray(r is SkinnedMeshRenderer skin ? skin.bones.Select(b => b ? b.name : "NULL") : Array.Empty<string>()) }));
                    record["nodes"] = new JArray(root.GetComponentsInChildren<Transform>(true).Select(t => AnimationUtility.CalculateTransformPath(t, animator ? animator.transform : root.transform)));
                    if (animator && animator.runtimeAnimatorController)
                        record["missingCurves"] = new JArray(animator.runtimeAnimatorController.animationClips.SelectMany(c => AnimationUtility.GetCurveBindings(c)
                            .Where(b => b.type != typeof(Animator) && b.path.Length > 0 && !animator.transform.Find(b.path))
                            .Select(b => new JObject { ["clip"] = c.name, ["path"] = b.path, ["type"] = b.type.Name, ["property"] = b.propertyName })));
                }
            }
            File.WriteAllText(FullRosterSkillProduction.Report + "/assembly-inspection.json", rows.ToString());
        }
    }
}
