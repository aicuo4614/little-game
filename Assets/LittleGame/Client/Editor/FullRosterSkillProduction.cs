using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    internal static class FullRosterSkillProduction
    {
        internal const string Report = "Reports/Skills/20261202-all-roster";
        private const string Art = "Assets/LittleGame/Art/SkillProduction";

        [MenuItem("Little Game/Skills/Repair Full Roster Assembly")]
        private static void RepairAssembly()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            foreach (string id in new[] { "H05", "H09" })
            {
                string path = "Assets/Package_Unit/Low/Base/Candidate_" + id + "/Candidate_" + id + ".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var mono = root.GetComponent<UnitMono>(); var old = root.transform.Find("Model");
                    var controller = mono.Animator.runtimeAnimatorController;
                    var replacement = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LittleGame/Art/ZeldaCandidateTrials/Prefabs/" + id + "-PolyArt.prefab"), root.transform);
                    replacement.name = "Model"; replacement.transform.localPosition = old.localPosition; replacement.transform.localRotation = old.localRotation; replacement.transform.localScale = old.localScale;
                    mono.Animator = replacement.GetComponentInChildren<Animator>(true); mono.Animator.runtimeAnimatorController = controller;
                    mono.Animator.applyRootMotion = false; mono.ActiveRoot = replacement.transform;
                    UnityEngine.Object.DestroyImmediate(old.gameObject); PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            string orcPath = "Assets/Package_Unit/Low/Base/Candidate_O02/Candidate_O02.prefab";
            var orc = PrefabUtility.LoadPrefabContents(orcPath);
            var source = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Characters/012_Orc_Berserker/Prefabs/Berserker.prefab"));
            try
            {
                var mono = orc.GetComponent<UnitMono>(); var target = mono.Animator.transform;
                var bones = target.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                foreach (var renderer in source.GetComponentsInChildren<Renderer>(true))
                {
                    bool valid = renderer is SkinnedMeshRenderer skin ? skin.sharedMesh : renderer.GetComponent<MeshFilter>()?.sharedMesh;
                    if (!valid) continue;
                    string name = "Equipped_" + renderer.name;
                    if (orc.GetComponentsInChildren<Transform>(true).Any(t => t.name == name)) continue;
                    var weapon = UnityEngine.Object.Instantiate(renderer.gameObject); weapon.name = name;
                    if (weapon.GetComponent<SkinnedMeshRenderer>() is SkinnedMeshRenderer skinned)
                    {
                        weapon.transform.SetParent(target, false);
                        skinned.bones = skinned.bones.Select(b => b && bones.TryGetValue(b.name, out var match) ? match : null).ToArray();
                        if (skinned.bones.Any(b => !b)) throw new InvalidOperationException("Sword has unmapped bones");
                        if (skinned.rootBone && bones.TryGetValue(skinned.rootBone.name, out var rootBone)) skinned.rootBone = rootBone;
                    }
                    else
                    {
                        if (!bones.TryGetValue(renderer.transform.parent.name, out var parent)) throw new InvalidOperationException("Weapon parent not found: " + renderer.transform.parent.name);
                        weapon.transform.SetParent(parent, false); weapon.transform.localPosition = renderer.transform.localPosition; weapon.transform.localRotation = renderer.transform.localRotation; weapon.transform.localScale = renderer.transform.localScale;
                    }
                    weapon.GetComponent<Renderer>().sharedMaterials = orc.GetComponentsInChildren<SkinnedMeshRenderer>().First(s => !s.name.StartsWith("Equipped_")).sharedMaterials;
                }
                PrefabUtility.SaveAsPrefabAsset(orc, orcPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(source); PrefabUtility.UnloadPrefabContents(orc); }
        }

        [MenuItem("Little Game/Skills/Probe Full Roster Sources")]
        private static void Probe()
        {
            var rows = new JArray();
            var input = JObject.Parse(File.ReadAllText(Report + "/input.json"));
            var paths = ((JArray)input["candidates"]).Select(r => (string)r["sourcePrefab"])
                .Concat(AssetDatabase.FindAssets("t:Model", new[] { "Assets/LittleGame/Art/LocalRosterSources/20261201/autoclash/Assets/Characters/003_Undead_BoneGuard" }).Select(AssetDatabase.GUIDToAssetPath));
            foreach (string path in paths.Distinct())
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!prefab) { rows.Add(new JObject { ["path"] = path, ["missing"] = true }); continue; }
                var animators = prefab.GetComponentsInChildren<Animator>(true);
                rows.Add(new JObject { ["path"] = path, ["animators"] = new JArray(animators.Select(a => new JObject {
                    ["path"] = AnimationUtility.CalculateTransformPath(a.transform, prefab.transform), ["human"] = a.isHuman,
                    ["avatar"] = a.avatar ? AssetDatabase.GetAssetPath(a.avatar) : "",
                    ["clips"] = new JArray(a.runtimeAnimatorController ? a.runtimeAnimatorController.animationClips.Select(c => c.name) : Array.Empty<string>()) })),
                    ["embeddedClips"] = new JArray(AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Select(c => c.name)),
                    ["skinned"] = new JArray(prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(s => new JObject { ["name"] = s.name, ["bones"] = s.bones.Length })),
                    ["transforms"] = new JArray(prefab.GetComponentsInChildren<Transform>(true).Select(t => AnimationUtility.CalculateTransformPath(t, prefab.transform))) });
            }
            File.WriteAllText(Report + "/source-probe.json", rows.ToString());
        }

        [MenuItem("Little Game/Skills/Prepare Full Roster For Authoring")]
        private static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            Directory.CreateDirectory(Art + "/Clips"); Directory.CreateDirectory(Art + "/Controllers");
            AssetDatabase.Refresh();
            var input = JObject.Parse(File.ReadAllText(Report + "/input.json"));
            var existing = JArray.Parse(File.ReadAllText(SkillProductionBuilder.Manifest)).OfType<JObject>().ToArray();
            var output = new JArray();
            foreach (JObject row in (JArray)input["candidates"])
            {
                string id = (string)row["id"];
                var record = (JObject)row.DeepClone(); output.Add(record);
                try
                {
                    string path = (string)row["sourcePrefab"];
                    string existingRole = ExistingRole(id);
                    if (existingRole != null)
                    {
                        record["address"] = existingRole + "/" + existingRole;
                        record["skills"] = new JArray(existing.Where(s => (string)s["heroId"] == existingRole).Select(s => s.DeepClone()));
                    }
                    else
                    {
                        string role = "Candidate_" + id;
                        string prefabPath = "Assets/Package_Unit/Low/Base/" + role + "/" + role + ".prefab";
                        if (!File.Exists(prefabPath)) BuildModel(row, role, prefabPath);
                        record["address"] = role + "/" + role;
                        record["skills"] = BuildTimelines(row, role, prefabPath);
                    }
                    record["status"] = "authoring_ready_manual_skills_pending";
                    record["runtimeRecruitable"] = existingRole != null;
                }
                catch (Exception ex) { record["status"] = "blocked"; record["error"] = ex.ToString(); }
            }
            File.WriteAllText(Report + "/manifest.json", output.ToString());
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        }

        private static string ExistingRole(string id) => id == "H01" ? "Knight" : id == "H02" ? "Ranger" : id == "H03" ? "Mage" : id == "H04" ? "Rogue"
            : id == "U01" ? "Skeleton_Warrior" : id == "U02" ? "Skeleton_Minion" : id == "U03" ? "Skeleton_Mage" : id == "U04" ? "Skeleton_Rogue" : null;

        private static void BuildModel(JObject row, string role, string path)
        {
            string source = (string)row["sourcePrefab"];
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(source);
            if (!prefab) throw new FileNotFoundException(source);
            var root = new GameObject(role);
            try
            {
                var model = UnityEngine.Object.Instantiate(prefab, root.transform); model.name = "Model";
                if ((string)row["id"] == "U05")
                {
                    var reference = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LittleGame/Art/LocalRosterTrials/Prefabs/U05.prefab");
                    var materials = reference.GetComponentsInChildren<Renderer>(true).First().sharedMaterials;
                    foreach (var renderer in model.GetComponentsInChildren<Renderer>(true)) renderer.sharedMaterials = materials;
                }
                foreach (var mono in model.GetComponentsInChildren<MonoBehaviour>(true)) if (mono) UnityEngine.Object.DestroyImmediate(mono);
                var animator = model.GetComponentInChildren<Animator>(true);
                if (!animator) throw new InvalidOperationException("No rig Animator: " + source);
                var available = new List<AnimationClip>();
                foreach (var a in model.GetComponentsInChildren<Animator>(true))
                    if (a.runtimeAnimatorController) available.AddRange(a.runtimeAnimatorController.animationClips);
                foreach (JObject clip in (JArray)row["availableClips"])
                    available.AddRange(AssetDatabase.LoadAllAssetsAtPath((string)clip["file"]).OfType<AnimationClip>());
                var controller = AnimatorController.CreateAnimatorControllerAtPath(Art + "/Controllers/" + role + ".controller");
                foreach (string state in new[] { "Idle", "Walk", "Attack" })
                {
                    string key = state.ToLowerInvariant();
                    string name = (string)row["clipSelections"]?[key] ?? (string)row["localActions"]?[key]?["clip"];
                    var clip = available.Distinct().FirstOrDefault(c => c.name == name)
                        ?? available.FirstOrDefault(c => c.name == state || c.name.EndsWith("_" + state, StringComparison.OrdinalIgnoreCase));
                    if (!clip) throw new InvalidOperationException("Missing " + state + " clip " + name);
                    var derived = UnityEngine.Object.Instantiate(clip); derived.name = role + "_" + state;
                    AnimationUtility.SetAnimationEvents(derived, Array.Empty<AnimationEvent>());
                    var settings = AnimationUtility.GetAnimationClipSettings(derived); settings.loopTime = state != "Attack";
                    AnimationUtility.SetAnimationClipSettings(derived, settings);
                    AssetDatabase.CreateAsset(derived, Art + "/Clips/" + derived.name + ".anim");
                    var node = controller.layers[0].stateMachine.AddState(state); node.motion = derived;
                    if (state == "Idle") controller.layers[0].stateMachine.defaultState = node;
                }
                animator.runtimeAnimatorController = controller; animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                var idle = controller.animationClips.First(c => c.name.EndsWith("_Idle")); idle.SampleAnimation(animator.gameObject, 0);
                var renderers = ExpansionCharacterTrials.Visible(root);
                var bounds = ExpansionCharacterTrials.BoundsOf(renderers);
                model.transform.localScale *= 1.18f / Mathf.Max(.01f, bounds.size.y);
                bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(root));
                model.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                var monoRoot = root.AddComponent<UnitMono>(); monoRoot.Animator = animator; monoRoot.ActiveRoot = model.transform; monoRoot.UseRootMotion = false;
                monoRoot.UnitNodeDatas = new List<UnitNodeData>();
                foreach (var item in new[] { (UnitNodeType.Root, Vector3.zero), (UnitNodeType.BodyCenter, new Vector3(0,.61f,0)),
                    (UnitNodeType.Head,new Vector3(0,1.04f,0)), (UnitNodeType.Spine,new Vector3(0,.66f,0)),
                    (UnitNodeType.LeftHand,new Vector3(-.25f,.65f,.2f)), (UnitNodeType.RightHand,new Vector3(.25f,.65f,.2f)), (UnitNodeType.Custom1,new Vector3(0,.72f,.4f)) })
                {
                    var node = new GameObject("Node_" + item.Item1).transform; node.SetParent(root.transform, false); node.localPosition = item.Item2;
                    monoRoot.UnitNodeDatas.Add(new UnitNodeData { UnitNodeType = item.Item1, UnitNodeTrans = node });
                }
                Directory.CreateDirectory(Path.GetDirectoryName(path)); PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        private static JArray BuildTimelines(JObject row, string role, string prefabPath)
        {
            var rows = new JArray();
            var animator = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath).GetComponentInChildren<Animator>(true);
            for (int slot = 0; slot <= 3; slot++)
            {
                string id = role.ToLowerInvariant() + (slot == 0 ? "_basic" : "_skill" + slot);
                string path = "Assets/Package_Unit/Timeline/Base/" + id + ".json";
                if (!File.Exists(path))
                {
                    // Animation-only authoring files: no invented damage, healing, mana or skill mechanics.
                    var config = new TimelineConfig { TimelineId = id, Description = row["name"] + (slot == 0 ? " 普攻待校准" : " 技能" + slot + "待编排"), PreviewCasterAddress = role + "/" + role };
                    config.Clips.Add(new TimelineClipPlayAnimatorConfig { Type = TimelineClipType.PlayAnimator, ClipKey = id + "_anim", PrefabPath = role + "/" + role,
                        ParamName = "Attack", AnimatorStateSpeed = 1, Duration = TimelineAnimatorTrack.MeasureDuration(animator, "Attack", 1), AffectedByHitStop = true });
                    File.WriteAllText(path, TimelineJsonUtil.ToJson(config, true));
                }
                rows.Add(new JObject { ["slot"] = slot, ["skillName"] = slot == 0 ? "普攻" : "技能" + slot + "（待设计）", ["timelineId"] = id,
                    ["path"] = path, ["manualReviewRequired"] = true, ["animationOnlyDraft"] = true });
            }
            return rows;
        }
    }
}
