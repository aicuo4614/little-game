using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    internal static class RosterSocketPreparation
    {
        internal const string Report = "Reports/Skills/20261202-roster-sockets";

        [MenuItem("Little Game/Skills/Capture Candidate Socket Review")]
        private static void CaptureSockets()
        {
            Directory.CreateDirectory(Report + "/sockets");
            var types = new[] { UnitNodeType.Root, UnitNodeType.BodyCenter, UnitNodeType.Head, UnitNodeType.Spine, UnitNodeType.LeftHand, UnitNodeType.RightHand, UnitNodeType.Custom1 };
            var colors = new[] { Color.white, Color.cyan, Color.yellow, Color.magenta, Color.blue, Color.red, Color.green };
            var materials = colors.Select(c => { var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetColor("_BaseColor", c); return m; }).ToArray();
            try
            {
                foreach (JObject plan in JArray.Parse(File.ReadAllText(Report + "/socket-plan.json")))
                {
                    var preview = ExpansionCharacterTrials.Preview(false);
                    try
                    {
                        var root = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>((string)plan["prefab"])); preview.AddSingleGO(root);
                        var mono = root.GetComponent<UnitMono>(); var visible = ExpansionCharacterTrials.Visible(root);
                        foreach (var node in mono.UnitNodeDatas)
                        {
                            int index = Array.IndexOf(types, node.UnitNodeType);
                            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere); marker.name = "ReviewOnly_" + node.UnitNodeType;
                            UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());
                            marker.GetComponent<Renderer>().sharedMaterial = materials[index];
                            marker.transform.SetParent(node.UnitNodeTrans, false);
                            var scale = node.UnitNodeTrans.lossyScale;
                            marker.transform.localScale = new Vector3(.055f / Mathf.Abs(scale.x), .055f / Mathf.Abs(scale.y), .055f / Mathf.Abs(scale.z));
                        }
                        foreach (string state in new[] { "Idle", "Walk", "Attack" })
                        {
                            var clip = TimelineAnimatorTrack.FindClip(mono.Animator, state); clip.SampleAnimation(mono.Animator.gameObject, clip.length * .3f);
                            var bounds = ExpansionCharacterTrials.BoundsOf(visible);
                            preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .75f, bounds.size.x * .8f, .65f);
                            preview.camera.transform.position = bounds.center + new Vector3(.25f, .5f, 1).normalized * 4;
                            preview.camera.transform.LookAt(bounds.center);
                            ExpansionCharacterTrials.Save(preview, 360, 440, Report + "/sockets/" + plan["id"] + "-" + state + ".png");
                        }
                    }
                    finally { preview.Cleanup(); }
                }
            }
            finally { foreach (var m in materials) UnityEngine.Object.DestroyImmediate(m); }
        }

        private static Transform ResolveBone(Animator animator, string target)
        {
            if (target == null) return null;
            if (target.StartsWith("$human:")) return animator.GetBoneTransform((HumanBodyBones)Enum.Parse(typeof(HumanBodyBones), target.Substring(7)));
            var matches = animator.GetComponentsInChildren<Transform>(true).Where(t => t.name == target).ToArray();
            if (matches.Length != 1) throw new InvalidOperationException("Bone is missing or ambiguous: " + target);
            return matches[0];
        }

        [MenuItem("Little Game/Skills/Attach Candidate Anatomical Sockets")]
        private static void AttachSockets()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            var results = new JArray();
            var expected = new System.Collections.Generic.Dictionary<UnitNodeType, Vector3> {
                [UnitNodeType.Root] = Vector3.zero, [UnitNodeType.BodyCenter] = new Vector3(0,.61f,0), [UnitNodeType.Head] = new Vector3(0,1.04f,0),
                [UnitNodeType.Spine] = new Vector3(0,.66f,0), [UnitNodeType.LeftHand] = new Vector3(-.25f,.65f,.2f),
                [UnitNodeType.RightHand] = new Vector3(.25f,.65f,.2f), [UnitNodeType.Custom1] = new Vector3(0,.72f,.4f) };
            foreach (JObject plan in JArray.Parse(File.ReadAllText(Report + "/socket-plan.json")))
            {
                string path = (string)plan["prefab"], id = (string)plan["id"];
                string backup = Report + "/preserved-sockets/" + id + ".prefab";
                var result = new JObject { ["id"] = id, ["pending"] = plan["pending"].DeepClone() }; results.Add(result);
                if (File.Exists(backup)) { result["status"] = "preserved_already_processed"; continue; }
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var mono = root.GetComponent<UnitMono>();
                    // 仅迁移仍是生成器默认值的挂点，用户手改过的模型整项跳过。
                    if (mono.UnitNodeDatas.Count != 7 || mono.UnitNodeDatas.Any(n => !n.UnitNodeTrans || n.UnitNodeTrans.parent != root.transform
                        || !expected.ContainsKey(n.UnitNodeType) || Vector3.Distance(n.UnitNodeTrans.localPosition, expected[n.UnitNodeType]) > .00001f))
                    { result["status"] = "preserved_manual_socket_changes"; continue; }
                    var targets = ((JObject)plan["targets"]).Properties().Where(p => p.Value.Type != JTokenType.Null)
                        .ToDictionary(p => (UnitNodeType)Enum.Parse(typeof(UnitNodeType), p.Name), p => ResolveBone(mono.Animator, (string)p.Value));
                    if (targets.Any(p => !p.Value)) throw new InvalidOperationException("Resolved null bone");
                    Directory.CreateDirectory(Path.GetDirectoryName(backup)); File.Copy(path, backup);
                    foreach (var node in mono.UnitNodeDatas)
                    {
                        if (!targets.TryGetValue(node.UnitNodeType, out var bone)) continue;
                        node.UnitNodeTrans.SetParent(bone, false); node.UnitNodeTrans.localPosition = Vector3.zero;
                        node.UnitNodeTrans.localRotation = Quaternion.identity; node.UnitNodeTrans.localScale = Vector3.one;
                    }
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    result["status"] = "anatomical_pivots_attached_emission_offsets_pending";
                    result["attached"] = targets.Count; result["backup"] = backup;
                }
                catch (Exception error) { result["status"] = "failed"; result["error"] = error.ToString(); }
                finally { PrefabUtility.UnloadPrefabContents(root); }
                File.WriteAllText(Report + "/socket-attachment.json", results.ToString());
            }
            File.WriteAllText(Report + "/socket-attachment.json", results.ToString());
        }

        [MenuItem("Little Game/Skills/Validate Candidate Socket Follow")]
        private static void ValidateSockets()
        {
            var results = new JArray();
            foreach (JObject plan in JArray.Parse(File.ReadAllText(Report + "/socket-plan.json")))
            {
                var root = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>((string)plan["prefab"]));
                try
                {
                    var mono = root.GetComponent<UnitMono>();
                    var nodes = new JArray();
                    foreach (var node in mono.UnitNodeDatas)
                    {
                        var target = plan["targets"]?[node.UnitNodeType.ToString()];
                        bool follows = target != null && target.Type != JTokenType.Null;
                        var bone = follows ? ResolveBone(mono.Animator, (string)target) : null;
                        float maxDistance = 0; var positions = new System.Collections.Generic.HashSet<string>();
                        foreach (string state in new[] { "Idle", "Walk", "Attack" })
                        {
                            var clip = TimelineAnimatorTrack.FindClip(mono.Animator, state);
                            for (int i = 0; i <= 30; i++)
                            {
                                clip.SampleAnimation(mono.Animator.gameObject, clip.length * i / 30);
                                positions.Add(node.UnitNodeTrans.position.ToString("F4"));
                                if (bone) maxDistance = Mathf.Max(maxDistance, Vector3.Distance(node.UnitNodeTrans.position, bone.position));
                            }
                        }
                        nodes.Add(new JObject { ["node"] = node.UnitNodeType.ToString(), ["bone"] = target?.DeepClone(),
                            ["parentCorrect"] = follows ? node.UnitNodeTrans.parent == bone : node.UnitNodeTrans.parent == root.transform,
                            ["maxDistanceToBone"] = maxDistance, ["differentPositions"] = positions.Count,
                            ["status"] = follows ? "anatomical_pivot_emission_offset_pending" : node.UnitNodeType == UnitNodeType.Root ? "stable_unit_root" : "anatomical_assignment_pending" });
                    }
                    results.Add(new JObject { ["id"] = plan["id"], ["samplesPerNode"] = 93, ["nodes"] = nodes,
                        ["followValid"] = nodes.OfType<JObject>().All(n => (bool)n["parentCorrect"] && (float)n["maxDistanceToBone"] < .00001f) });
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            File.WriteAllText(Report + "/socket-follow-validation.json", results.ToString());
        }

        [MenuItem("Little Game/Skills/Apply Bone Guard Recovered Model")]
        private static void ApplyGuardModel()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            const string path = "Assets/Package_Unit/Low/Base/Candidate_U05/Candidate_U05.prefab";
            const string recovered = "Assets/LittleGame/Art/BoneGuardRecovery/U05-Recovered.prefab";
            string backup = Report + "/preserved/Candidate_U05.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            if (!File.Exists(backup)) File.Copy(path, backup);
            else throw new InvalidOperationException("Repair already attempted; inspect report instead of overwriting manual edits");
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var mono = root.GetComponent<UnitMono>(); var old = root.transform.Find("Model");
                var reference = AssetDatabase.LoadAssetAtPath<GameObject>(recovered).transform.GetChild(0);
                var model = UnityEngine.Object.Instantiate(reference.gameObject, root.transform); model.name = "Model";
                model.transform.localPosition = reference.localPosition; model.transform.localRotation = reference.localRotation; model.transform.localScale = reference.localScale;
                mono.Animator = model.GetComponentInChildren<Animator>(true); mono.ActiveRoot = model.transform; mono.UseRootMotion = false;
                mono.Animator.applyRootMotion = false;
                UnityEngine.Object.DestroyImmediate(old.gameObject);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            foreach (string file in new[] { "input.json", "manifest.json" })
            {
                string filePath = FullRosterSkillProduction.Report + "/" + file;
                var document = JToken.Parse(File.ReadAllText(filePath));
                var rows = document is JArray array ? array : (JArray)document["candidates"];
                var row = rows.OfType<JObject>().Single(r => (string)r["id"] == "U05");
                row["sourcePrefab"] = recovered;
                row["clipSelections"] = new JObject { ["idle"] = "U05-Recovered_Idle", ["walk"] = "U05-Recovered_Walk", ["attack"] = "U05-Recovered_Attack" };
                row["recoveryNote"] = "Original BoneGuard_1 Generic rig, original Ally palette; replacement model only, four authored timelines preserved";
                File.WriteAllText(filePath, document.ToString());
            }
            File.WriteAllText(Report + "/u05-applied.json", new JObject { ["prefab"] = path, ["source"] = recovered, ["backup"] = backup, ["timelinesWritten"] = 0 }.ToString());
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Little Game/Skills/Build Bone Guard Recovery Trial")]
        private static void BuildGuardTrial()
        {
            const string art = "Assets/LittleGame/Art/BoneGuardRecovery";
            const string source = art + "/Sources/003_Undead_BoneGuard_1.FBX";
            Directory.CreateDirectory(Report + "/images");
            string path = art + "/U05-Recovered.prefab";
            if (!File.Exists(path))
            {
                var root = new GameObject("U05-Recovered");
                try
                {
                    var model = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(source), root.transform); model.name = "Model";
                    var animator = model.GetComponentInChildren<Animator>(true);
                    var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/LittleGame/Art/LocalRosterTrials/Materials/ffe382140d611ae0150cde5081658024.mat");
                    foreach (var r in model.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = new[] { material };
                    var clips = AssetDatabase.LoadAllAssetsAtPath(source).OfType<AnimationClip>().ToArray();
                    var controller = AnimatorController.CreateAnimatorControllerAtPath(art + "/U05-Recovered.controller");
                    foreach (var pair in new[] { ("Idle", "Idle"), ("Walk", "walk"), ("Attack", "Attack") })
                    {
                        var clip = UnityEngine.Object.Instantiate(clips.Single(c => c.name == pair.Item2)); clip.name = "U05-Recovered_" + pair.Item1;
                        AnimationUtility.SetAnimationEvents(clip, Array.Empty<AnimationEvent>());
                        var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = pair.Item1 != "Attack";
                        AnimationUtility.SetAnimationClipSettings(clip, settings);
                        AssetDatabase.CreateAsset(clip, art + "/" + clip.name + ".anim");
                        var node = controller.layers[0].stateMachine.AddState(pair.Item1); node.motion = clip;
                        if (pair.Item1 == "Idle") controller.layers[0].stateMachine.defaultState = node;
                    }
                    animator.runtimeAnimatorController = controller; animator.applyRootMotion = false;
                    controller.animationClips.Single(c => c.name.EndsWith("Idle")).SampleAnimation(animator.gameObject, 0);
                    var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(root));
                    model.transform.localScale *= 1.18f / bounds.size.y;
                    bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(root));
                    model.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            var preview = ExpansionCharacterTrials.Preview(false);
            try
            {
                var root = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path)); preview.AddSingleGO(root);
                var animator = root.GetComponentInChildren<Animator>(true);
                foreach (string state in new[] { "Idle", "Walk", "Attack" })
                {
                    var clip = TimelineAnimatorTrack.FindClip(animator, state); clip.SampleAnimation(animator.gameObject, .25f);
                    var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(root));
                    preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .75f, bounds.size.x * .8f, .65f);
                    preview.camera.transform.position = bounds.center + new Vector3(.25f, .5f, 1).normalized * 4;
                    preview.camera.transform.LookAt(bounds.center);
                    ExpansionCharacterTrials.Save(preview, 540, 660, Report + "/images/U05-recovered-" + state + ".png");
                }
            }
            finally { preview.Cleanup(); }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Little Game/Skills/Probe Roster Socket Sources")]
        private static void Probe()
        {
            Directory.CreateDirectory(Report);
            var rows = new JArray();
            var paths = JArray.Parse(File.ReadAllText(FullRosterSkillProduction.Report + "/manifest.json"))
                .Select(r => "Assets/Package_Unit/Low/Base/" + r["address"] + ".prefab")
                .Concat(AssetDatabase.FindAssets("t:Model", new[] { "Assets/LittleGame/Art/BoneGuardRecovery/Sources" }).Select(AssetDatabase.GUIDToAssetPath));
            foreach (string path in paths)
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var animator = root.GetComponentInChildren<Animator>(true);
                rows.Add(new JObject { ["path"] = path, ["animator"] = animator != null, ["human"] = animator && animator.isHuman,
                    ["avatarValid"] = animator && animator.avatar && animator.avatar.isValid,
                    ["clips"] = new JArray(AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Select(c => c.name)),
                    ["nodes"] = new JArray(root.GetComponentsInChildren<Transform>(true).Select(t => AnimationUtility.CalculateTransformPath(t, animator ? animator.transform : root.transform))),
                    ["meshes"] = new JArray(root.GetComponentsInChildren<Renderer>(true).Where(r => r is SkinnedMeshRenderer || r.GetComponent<MeshFilter>()).Select(r => new JObject {
                        ["name"] = r.name, ["vertices"] = r is SkinnedMeshRenderer s ? s.sharedMesh?.vertexCount : r.GetComponent<MeshFilter>()?.sharedMesh?.vertexCount,
                        ["bones"] = r is SkinnedMeshRenderer sk ? sk.bones.Length : 0,
                        ["material"] = new JArray(r.sharedMaterials.Select(m => m ? m.name : "NULL")) })) });
            }
            File.WriteAllText(Report + "/source-probe.json", rows.ToString());
        }
    }
}
