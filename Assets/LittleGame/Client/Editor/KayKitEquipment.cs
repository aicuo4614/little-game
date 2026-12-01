using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    /// <summary>现有人类KayKit角色的原配武器，使用作者原生handslot，不改玩法绑点。</summary>
    internal static class KayKitEquipment
    {
        private const string Report = "Reports/Design/20261201-unit-equipment";
        internal static readonly string[] Roles = { "Knight", "Ranger", "Mage", "Rogue" };

        internal static void Attach(GameObject root, string role)
        {
            if (!Roles.Contains(role)) return;
            var items = role == "Knight" ? new[] { "sword_1handed:r", "shield_badge_color:l" } :
                role == "Ranger" ? new[] { "bow_withString:l" } :
                role == "Mage" ? new[] { "staff:r" } : new[] { "dagger:r" };
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/LittleGame/Art/UnitGenerated/Materials/" + role + ".mat");
            if (!material || material.shader.name != "Roco/Character") throw new InvalidOperationException("Missing role Roco material: " + role);
            foreach (string item in items)
            {
                var parts = item.Split(':');
                string slotName = parts[1].EndsWith("r") ? "handslot.r" : "handslot.l";
                var slot = root.GetComponentsInChildren<Transform>(true).Single(t => t.name == slotName);
                string name = "Equipped_" + parts[0];
                if (slot.Find(name)) continue;
                string path = "Assets/LittleGame/Art/UnitSources/KayKit/Equipment/" + parts[0] + ".fbx";
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!source) throw new FileNotFoundException(path);
                var instance = UnityEngine.Object.Instantiate(source, slot);
                instance.name = name;
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                instance.transform.localScale = Vector3.one;
                foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterials = Enumerable.Repeat(material, renderer.sharedMaterials.Length).ToArray();
            }
        }

        [MenuItem("Little Game/Characters/Equip Existing KayKit Humans")]
        internal static void EquipExisting()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            Directory.CreateDirectory(Report);
            var rows = new JArray();
            foreach (string role in Roles)
            {
                string path = UnitAssetBuilder.PackageUnitRoot + "/" + role + "/" + role + ".prefab";
                string beforeFile = Report + "/" + role + "-before.prefab.txt";
                if (!File.Exists(beforeFile)) File.Copy(path, beforeFile);
                Capture(path, role, "before");
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var before = Nodes(root);
                    Attach(root, role);
                    if (!JToken.DeepEquals(before, Nodes(root))) throw new InvalidOperationException("Equipment modified existing binding transforms: " + role);
                    var bodyRenderers = root.GetComponentsInChildren<Renderer>(true).Where(r => !IsEquipment(r.transform)).ToArray();
                    var allRenderers = root.GetComponentsInChildren<Renderer>(true);
                    var bodyBounds = ExpansionCharacterTrials.BoundsOf(bodyRenderers);
                    var equippedBounds = ExpansionCharacterTrials.BoundsOf(allRenderers);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    rows.Add(new JObject { ["role"] = role, ["prefab"] = path, ["bindingsUnchanged"] = true,
                        ["bodyHeight"] = bodyBounds.size.y, ["equippedHeight"] = equippedBounds.size.y,
                        ["heightRatio"] = equippedBounds.size.y / bodyBounds.size.y,
                        ["equipment"] = Equipment(root) });
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
                Capture(path, role, "after");
            }
            AssetDatabase.SaveAssets();
            File.WriteAllText(Report + "/equipment.json", new JObject { ["scope"] = "Original authored hand slots; no gameplay/clip/node changes", ["roles"] = rows }.ToString());
        }

        private static JObject Nodes(GameObject root) => new JObject(root.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("Node_"))
            .Select(t => new JProperty(AnimationUtility.CalculateTransformPath(t, root.transform),
                new JObject { ["position"] = t.localPosition.ToString("R"), ["rotation"] = t.localRotation.ToString("R"), ["scale"] = t.localScale.ToString("R") })));

        private static JArray Equipment(GameObject root) => new JArray(root.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("Equipped_"))
            .Select(t => new JObject { ["path"] = AnimationUtility.CalculateTransformPath(t, root.transform),
                ["slotOffset"] = t.localPosition.magnitude, ["renderers"] = t.GetComponentsInChildren<Renderer>().Length }));

        internal static bool IsEquipment(Transform node)
        {
            for (var current = node; current; current = current.parent)
                if (current.name.StartsWith("Equipped_", StringComparison.Ordinal)) return true;
            return false;
        }

        private static void Capture(string path, string role, string stage)
        {
            foreach (var action in new[] { "Idle", "Walk", "Attack" })
            {
                string file = Report + "/" + role + "-" + stage + "-" + action + ".png";
                if (stage == "before" && File.Exists(file)) continue;
                var preview = ExpansionCharacterTrials.Preview(true);
                try
                {
                    var instance = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                    preview.AddSingleGO(instance);
                    var clip = instance.GetComponentInChildren<Animator>().runtimeAnimatorController.animationClips.Single(c => c.name == role + "_" + action);
                    clip.SampleAnimation(instance, clip.length * (action == "Attack" ? .45f : .25f));
                    instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                    var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(instance));
                    preview.camera.orthographicSize = Mathf.Max(bounds.size.y * .72f, bounds.size.x * .72f);
                    preview.camera.transform.position = bounds.center + new Vector3(.25f, .58f, -1).normalized * 3.4f;
                    preview.camera.transform.LookAt(bounds.center);
                    ExpansionCharacterTrials.Save(preview, 640, 768, file);
                }
                finally { preview.Cleanup(); }
            }
        }

        [MenuItem("Little Game/Characters/Inspect Live KayKit Equipment")]
        internal static void InspectLive()
        {
            Directory.CreateDirectory(Report);
            var rows = new JArray();
            foreach (var animator in UnityEngine.Object.FindObjectsOfType<Animator>())
            {
                var equipment = Equipment(animator.gameObject);
                if (equipment.Count > 0) rows.Add(new JObject { ["object"] = animator.name, ["equipment"] = equipment });
            }
            File.WriteAllText(Report + "/live-equipment.json", rows.ToString());
        }
    }
}
