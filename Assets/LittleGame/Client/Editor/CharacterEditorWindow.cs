using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    /// <summary>英雄和怪物共用的角色绑点入口，直接编辑实战预制体。</summary>
    public sealed class CharacterEditorWindow : EditorWindow
    {
        [SerializeField] private GameObject prefab;
        private Vector2 scroll;
        private UnitNodeType newType = UnitNodeType.Custom2;
        private Transform parent;
        private Transform selected;
        private string message;

        [MenuItem("Little Game/角色编辑器")]
        public static void Open()
        {
            var window = GetWindow<CharacterEditorWindow>("角色编辑器");
            window.minSize = new Vector2(460, 520);
            if (!window.docked) window.position = new Rect(100, 100, 560, 680);
            if (!window.prefab) window.prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Package_Unit/Low/Base/Knight/Knight.prefab");
            window.Show();
            window.Focus();
        }

        internal static CharacterEditorWindow OpenPrefab(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!asset || !path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("请选择有效角色预制体。");
            var current = PrefabStageUtility.GetCurrentPrefabStage();
            if (current != null && current.assetPath != path && current.scene.isDirty)
                throw new InvalidOperationException("当前预制体有未保存修改，请先保存。");
            Open();
            var window = GetWindow<CharacterEditorWindow>();
            window.prefab = asset;
            Selection.activeObject = asset;
            PrefabStageUtility.OpenPrefab(path);
            ActiveEditorTracker.sharedTracker.ForceRebuild();
            window.Repaint();
            return window;
        }

        private void OnEnable() => SceneView.duringSceneGui += DrawScene;
        private void OnDisable() => SceneView.duringSceneGui -= DrawScene;

        internal UnitMono CurrentUnit()
        {
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (!prefab || stage == null || stage.assetPath != AssetDatabase.GetAssetPath(prefab)) return null;
            return stage.prefabContentsRoot.GetComponent<UnitMono>();
        }

        private void OnGUI()
        {
            GUILayout.Toolbar(0, new[] { "绑点" });
            prefab = (GameObject)EditorGUILayout.ObjectField("角色预制体", prefab, typeof(GameObject), false);
            if (GUILayout.Button("使用 Project 选中的角色")) prefab = Selection.activeObject as GameObject;
            using (new EditorGUI.DisabledScope(!prefab || EditorApplication.isPlaying))
            {
                if (GUILayout.Button("打开角色预制体"))
                {
                    string path = AssetDatabase.GetAssetPath(prefab);
                    if (path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) PrefabStageUtility.OpenPrefab(path);
                    else message = "请选择 .prefab 角色资源。";
                }
            }
            var unit = CurrentUnit();
            if (!unit)
            {
                EditorGUILayout.HelpBox("选择角色并打开预制体后编辑。绑点随预制体保存，技能预览和实战共用。", MessageType.Info);
                var stage = PrefabStageUtility.GetCurrentPrefabStage();
                if (stage != null && prefab && stage.assetPath == AssetDatabase.GetAssetPath(prefab)
                    && GUILayout.Button("初始化角色绑点"))
                {
                    Undo.RegisterFullObjectHierarchyUndo(stage.prefabContentsRoot, "初始化绑点");
                    UnitMonoBinder.EnsureBound(stage.prefabContentsRoot);
                    EditorSceneManager.MarkSceneDirty(stage.scene);
                }
                return;
            }
            using (new EditorGUI.DisabledScope(EditorApplication.isPlaying))
            {
                if (GUILayout.Button("自动补齐骨骼绑定"))
                {
                    CharacterBindingOperations.AutoBind(unit);
                }
                scroll = EditorGUILayout.BeginScrollView(scroll);
                foreach (var row in unit.UnitNodeDatas.ToArray()) DrawRow(unit, row);
                EditorGUILayout.EndScrollView();
                newType = (UnitNodeType)EditorGUILayout.EnumPopup("新增点类型", newType);
                parent = (Transform)EditorGUILayout.ObjectField("新点父骨骼", parent, typeof(Transform), true);
                if (GUILayout.Button("在父骨骼下创建绑点")) CreatePoint(unit);
                if (GUILayout.Button("保存角色与绑点")) Save(unit);
            }
            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, MessageType.Info);
        }

        private void DrawRow(UnitMono unit, UnitNodeData row)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(row.UnitNodeType.ToString());
            if (GUILayout.Button("定位", GUILayout.Width(48)))
            {
                selected = row.UnitNodeTrans;
                Selection.activeTransform = selected;
                if (selected && SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.Frame(new Bounds(selected.position, Vector3.one), false);
            }
            if (GUILayout.Button("解除", GUILayout.Width(48)))
            {
                CharacterBindingOperations.Remove(unit, row.UnitNodeType);
            }
            EditorGUILayout.EndHorizontal();
            var next = (Transform)EditorGUILayout.ObjectField("绑定骨骼 / 节点", row.UnitNodeTrans, typeof(Transform), true);
            if (next != row.UnitNodeTrans)
            {
                if (next && next != unit.transform && !next.IsChildOf(unit.transform)) message = "绑定目标必须属于当前角色。";
                else
                {
                    if (next) CharacterBindingOperations.Bind(unit, row.UnitNodeType, next);
                    else CharacterBindingOperations.Remove(unit, row.UnitNodeType);
                }
            }
            if (row.UnitNodeTrans)
            {
                var node = row.UnitNodeTrans;
                EditorGUI.BeginChangeCheck();
                var nextParent = (Transform)EditorGUILayout.ObjectField("父骨骼", node.parent, typeof(Transform), true);
                var position = EditorGUILayout.Vector3Field("局部位置", node.localPosition);
                var rotation = EditorGUILayout.Vector3Field("局部旋转", node.localEulerAngles);
                if (EditorGUI.EndChangeCheck())
                {
                    try { CharacterBindingOperations.Move(unit, node, nextParent, position, rotation); }
                    catch (Exception exception) { message = exception.Message; }
                }
            }
            EditorGUILayout.EndVertical();
        }

        private void CreatePoint(UnitMono unit)
        {
            if (!CharacterNodePersistence.IsPhysical(newType)) { message = "请选择实体绑点类型。"; return; }
            if (unit.UnitNodeDatas.Any(x => x.UnitNodeType == newType)) { message = "该类型已有绑定，请先解除或修改绑定目标。"; return; }
            var targetParent = parent ? parent : unit.transform;
            if (targetParent != unit.transform && !targetParent.IsChildOf(unit.transform)) { message = "父骨骼必须属于当前角色。"; return; }
            try
            {
                selected = CharacterBindingOperations.Create(unit, newType, targetParent);
                Selection.activeTransform = selected;
            }
            catch (Exception exception) { message = exception.Message; }
        }

        private void Save(UnitMono unit)
        {
            try
            {
                string path = AssetDatabase.GetAssetPath(prefab);
                CharacterNodePersistence.Save(unit, path);
                message = "角色和绑点已保存，重新创建技能预览或战斗单位后生效。";
            }
            catch (Exception exception) { message = exception.Message; Debug.LogException(exception); }
        }

        private void DrawScene(SceneView view)
        {
            var unit = CurrentUnit();
            if (!unit || unit.UnitNodeDatas == null) return;
            foreach (var row in unit.UnitNodeDatas)
            {
                var node = row.UnitNodeTrans;
                if (!node) continue;
                float size = HandleUtility.GetHandleSize(node.position) * .06f;
                Handles.color = node == selected ? Color.yellow : Color.cyan;
                Handles.Label(node.position + Vector3.up * size, row.UnitNodeType.ToString());
                if (Handles.Button(node.position, node.rotation, size, size, Handles.SphereHandleCap))
                {
                    selected = node;
                    Selection.activeTransform = node;
                    Repaint();
                }
            }
            if (!selected || !selected.IsChildOf(unit.transform)) return;
            EditorGUI.BeginChangeCheck();
            Vector3 position = Handles.PositionHandle(selected.position, selected.rotation);
            Quaternion rotation = Handles.RotationHandle(selected.rotation, position);
            if (EditorGUI.EndChangeCheck())
            {
                CharacterBindingOperations.Move(unit, selected, selected.parent,
                    selected.parent.InverseTransformPoint(position),
                    (Quaternion.Inverse(selected.parent.rotation) * rotation).eulerAngles);
                Repaint();
            }
        }
    }

    /// <summary>保存路径映射和编辑后的节点变换，重建角色资源时恢复。</summary>
    internal static class CharacterNodePersistence
    {
        [Serializable] private sealed class Snapshot
        {
            public List<Entry> Nodes = new List<Entry>();
        }
        [Serializable] private sealed class Entry
        {
            public UnitNodeType NodeType;
            public string Path;
            public Vector3 Position;
            public Vector3 Euler;
            public Vector3 Scale;
            public bool HasTransform = true;
        }

        internal static bool IsPhysical(UnitNodeType type) => type != UnitNodeType.None
            && type != UnitNodeType.Transform && type != UnitNodeType.World
            && type != UnitNodeType.GroupCenter && type != UnitNodeType.UnitOriginPos;

        private static string JsonPath(string prefabPath) => System.IO.Path.ChangeExtension(prefabPath, null) + UnitNodeDataPathUtil.JsonSuffix;

        [MenuItem("Little Game/Combat/Verify All Character Bindings")]
        private static void VerifyAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("请退出 Play 后验证。");
            var results = new List<object>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { UnitAssetBuilder.PackageUnitRoot }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var unit = root.GetComponent<UnitMono>();
                    if (!unit || unit.UnitNodeDatas == null || unit.UnitNodeDatas.Count != 7)
                        throw new InvalidDataException("标准七类绑点缺失 " + path);
                    var expected = unit.UnitNodeDatas.Select(row => new
                    {
                        row.UnitNodeType,
                        path = row.UnitNodeTrans ? AnimationUtility.CalculateTransformPath(row.UnitNodeTrans, root.transform) : null,
                        position = row.UnitNodeTrans ? row.UnitNodeTrans.localPosition : Vector3.zero,
                        rotation = row.UnitNodeTrans ? row.UnitNodeTrans.localRotation : Quaternion.identity,
                        scale = row.UnitNodeTrans ? row.UnitNodeTrans.localScale : Vector3.zero
                    }).ToArray();
                    if (expected.Any(x => x.path == null) || expected.Select(x => x.UnitNodeType).Distinct().Count() != 7)
                        throw new InvalidDataException("空引用或重复绑点 " + path);
                    unit.UnitNodeDatas.Clear();
                    unit.ClearNodeCache();
                    foreach (var node in root.GetComponentsInChildren<Transform>(true).Reverse().ToArray())
                        if (node && node.name.StartsWith("Node_", StringComparison.Ordinal)) UnityEngine.Object.DestroyImmediate(node.gameObject);
                    Restore(unit, path);
                    foreach (var entry in expected)
                    {
                        var node = unit.FindNodeTransform(entry.UnitNodeType);
                        if (!node || AnimationUtility.CalculateTransformPath(node, root.transform) != entry.path
                            || Vector3.Distance(node.localPosition, entry.position) > .0001f
                            || Quaternion.Angle(node.localRotation, entry.rotation) > .01f
                            || Vector3.Distance(node.localScale, entry.scale) > .0001f)
                            throw new InvalidDataException("恢复变换不一致 " + path + " " + entry.UnitNodeType);
                    }
                    UnitNodeDataApplyUtil.Apply(unit, root.transform, MonsterNodeDataJsonUtil.FromJson(File.ReadAllText(JsonPath(path))));
                    if (unit.UnitNodeDatas.Count != 7 || unit.UnitNodeDatas.Any(x => !x.UnitNodeTrans))
                        throw new InvalidDataException("技能预览绑定失败 " + path);
                    results.Add(new { path, bindings = 7, restored = true, previewCompatible = true });
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            const string output = "Reports/Art/CharacterBindings/20261130/all-validation.json";
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output));
            File.WriteAllText(output, Newtonsoft.Json.JsonConvert.SerializeObject(results, Newtonsoft.Json.Formatting.Indented));
            Debug.Log("[CharacterEditor] PASS 全角色绑点保存回读、层级重建、变换恢复、技能预览兼容，共 " + results.Count + " 名角色。");
        }

        [MenuItem("Little Game/Combat/Verify Character Bindings")]
        private static void Verify()
        {
            const string source = "Assets/Package_Unit/Low/Base/Knight/Knight.prefab";
            const string temporary = "Assets/LittleGame/CharacterBindingVerification.prefab";
            if (File.Exists(temporary) || File.Exists(JsonPath(temporary)))
                throw new IOException("验证临时路径已存在。");
            GameObject root = null;
            GameObject rebuilt = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(source);
                var unit = root.GetComponent<UnitMono>();
                var node = new GameObject("Node_Custom2").transform;
                node.SetParent(root.transform, false);
                node.localPosition = new Vector3(.2f, .8f, .3f);
                unit.UnitNodeDatas.Add(new UnitNodeData { UnitNodeType = UnitNodeType.Custom2, UnitNodeTrans = node });
                Save(unit, temporary);
                PrefabUtility.UnloadPrefabContents(root);
                root = PrefabUtility.LoadPrefabContents(temporary);
                var saved = root.GetComponent<UnitMono>().FindNodeTransform(UnitNodeType.Custom2);
                if (!saved || Vector3.Distance(saved.localPosition, new Vector3(.2f, .8f, .3f)) > .0001f)
                    throw new InvalidDataException("预制体绑点保存回读失败。");
                rebuilt = PrefabUtility.LoadPrefabContents(source);
                var rebuiltUnit = rebuilt.GetComponent<UnitMono>();
                // 模拟角色重新生成时手工挂点层级尚不存在。
                foreach (var existing in rebuilt.GetComponentsInChildren<Transform>(true).Reverse().ToArray())
                    if (existing && existing.name.StartsWith("Node_", StringComparison.Ordinal)) UnityEngine.Object.DestroyImmediate(existing.gameObject);
                rebuiltUnit.UnitNodeDatas.Clear();
                Restore(rebuiltUnit, temporary);
                var restored = rebuiltUnit.FindNodeTransform(UnitNodeType.Custom2);
                if (!restored || Vector3.Distance(restored.localPosition, saved.localPosition) > .0001f)
                    throw new InvalidDataException("资源重建绑点恢复失败。");
                var config = MonsterNodeDataJsonUtil.FromJson(File.ReadAllText(JsonPath(temporary)));
                if (config.Nodes.Count != rebuiltUnit.UnitNodeDatas.Count)
                    throw new InvalidDataException("技能预览 JSON 格式兼容检查失败。");
                Debug.Log("[CharacterEditor] PASS 保存回读、资源重建恢复、技能预览 JSON 兼容。临时资源已清理。");
            }
            finally
            {
                if (root) PrefabUtility.UnloadPrefabContents(root);
                if (rebuilt) PrefabUtility.UnloadPrefabContents(rebuilt);
                AssetDatabase.DeleteAsset(temporary);
                AssetDatabase.DeleteAsset(JsonPath(temporary));
            }
        }

        internal static void Save(UnitMono unit, string prefabPath)
        {
            var snapshot = new Snapshot();
            var types = new HashSet<UnitNodeType>();
            foreach (var row in unit.UnitNodeDatas)
            {
                var node = row.UnitNodeTrans;
                if (!node || !IsPhysical(row.UnitNodeType) || !types.Add(row.UnitNodeType))
                    throw new InvalidOperationException("存在空绑点、重复类型或虚拟节点，请修正后保存。");
                if (node != unit.transform && !node.IsChildOf(unit.transform))
                    throw new InvalidOperationException("绑点目标必须属于当前角色。");
                snapshot.Nodes.Add(new Entry { NodeType = row.UnitNodeType,
                    Path = AnimationUtility.CalculateTransformPath(node, unit.transform),
                    Position = node.localPosition, Euler = node.localEulerAngles, Scale = node.localScale });
            }
            if (!PrefabUtility.SaveAsPrefabAsset(unit.gameObject, prefabPath)) throw new IOException("角色预制体保存失败。");
            File.WriteAllText(JsonPath(prefabPath), JsonUtility.ToJson(snapshot, true));
            AssetDatabase.ImportAsset(JsonPath(prefabPath));
        }

        internal static void Restore(UnitMono unit, string prefabPath)
        {
            string path = JsonPath(prefabPath);
            if (!File.Exists(path)) return;
            var snapshot = JsonUtility.FromJson<Snapshot>(File.ReadAllText(path));
            if (snapshot?.Nodes == null) throw new InvalidDataException("角色绑点数据无法读取 " + path);
            var bindings = new List<UnitNodeData>();
            foreach (var entry in snapshot.Nodes.OrderBy(x => x.Path.Count(c => c == '/')))
            {
                var node = string.IsNullOrEmpty(entry.Path) ? unit.transform : unit.transform.Find(entry.Path);
                if (!node)
                {
                    int split = entry.Path.LastIndexOf('/');
                    var parent = split < 0 ? unit.transform : unit.transform.Find(entry.Path.Substring(0, split));
                    string name = entry.Path.Substring(split + 1);
                    if (!parent || !name.StartsWith("Node_", StringComparison.Ordinal))
                        throw new InvalidDataException("重建角色缺少绑点骨骼 " + entry.Path);
                    node = new GameObject(name).transform;
                    node.SetParent(parent, false);
                }
                if (entry.HasTransform)
                {
                    node.localPosition = entry.Position;
                    node.localEulerAngles = entry.Euler;
                    node.localScale = entry.Scale;
                }
                bindings.Add(new UnitNodeData { UnitNodeType = entry.NodeType, UnitNodeTrans = node });
            }
            unit.UnitNodeDatas = bindings;
            unit.ClearNodeCache();
        }
    }
}
