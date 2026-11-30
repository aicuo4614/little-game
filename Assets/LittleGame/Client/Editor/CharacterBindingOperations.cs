using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    /// <summary>角色窗口与 MCP 共用的绑定修改入口，只修改当前 Prefab Stage。</summary>
    internal static class CharacterBindingOperations
    {
        internal static void Bind(UnitMono unit, UnitNodeType type, Transform target)
        {
            ValidateType(type);
            ValidateTarget(unit, target);
            Undo.IncrementCurrentGroup();
            SetBinding(unit, type, target);
        }

        private static void SetBinding(UnitMono unit, UnitNodeType type, Transform target)
        {
            Undo.RecordObject(unit, "绑定角色节点");
            var row = unit.UnitNodeDatas.FirstOrDefault(x => x.UnitNodeType == type);
            if (row == null) unit.UnitNodeDatas.Add(new UnitNodeData { UnitNodeType = type, UnitNodeTrans = target });
            else row.UnitNodeTrans = target;
            Changed(unit);
        }

        internal static Transform Create(UnitMono unit, UnitNodeType type, Transform parent)
        {
            ValidateType(type);
            ValidateTarget(unit, parent);
            if (unit.UnitNodeDatas.Any(x => x.UnitNodeType == type))
                throw new InvalidOperationException("该类型已有绑定，请先解除或重新指定目标。");
            string name = "Node_" + type;
            if (parent.Find(name)) throw new InvalidOperationException("父节点下已有同名节点，请绑定现有节点。");
            Undo.IncrementCurrentGroup();
            var node = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(node, "创建角色绑点");
            node.transform.SetParent(parent, false);
            SetBinding(unit, type, node.transform);
            return node.transform;
        }

        internal static void Move(UnitMono unit, Transform node, Transform parent, Vector3 position, Vector3 euler)
        {
            ValidateTarget(unit, node);
            ValidateTarget(unit, parent);
            if (node == unit.transform || parent == node || parent.IsChildOf(node))
                throw new InvalidOperationException("不能移动角色根或建立循环父子关系。");
            if (!Finite(position) || !Finite(euler)) throw new ArgumentException("位置与旋转必须为有限数。");
            Undo.IncrementCurrentGroup();
            if (node.parent != parent) Undo.SetTransformParent(node, parent, "调整绑点父骨骼");
            Undo.RecordObject(node, "调整角色绑点");
            node.localPosition = position;
            node.localEulerAngles = euler;
            Changed(unit);
        }

        internal static void Remove(UnitMono unit, UnitNodeType type)
        {
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(unit, "解除角色绑点");
            unit.UnitNodeDatas.RemoveAll(x => x.UnitNodeType == type);
            Changed(unit);
        }

        internal static void AutoBind(UnitMono unit)
        {
            Undo.IncrementCurrentGroup();
            Undo.RegisterFullObjectHierarchyUndo(unit.gameObject, "自动补齐角色绑点");
            UnitMonoBinder.EnsureBound(unit.gameObject);
            Changed(unit);
        }

        internal static void Changed(UnitMono unit)
        {
            unit.ClearNodeCache();
            Undo.FlushUndoRecordObjects();
            EditorUtility.SetDirty(unit);
            EditorSceneManager.MarkSceneDirty(unit.gameObject.scene);
            SceneView.RepaintAll();
        }

        private static void ValidateType(UnitNodeType type)
        {
            if (!Enum.IsDefined(typeof(UnitNodeType), type) || !CharacterNodePersistence.IsPhysical(type))
                throw new ArgumentException("请选择实体绑点类型。");
        }

        private static void ValidateTarget(UnitMono unit, Transform target)
        {
            if (!target || target != unit.transform && !target.IsChildOf(unit.transform))
                throw new ArgumentException("目标必须属于当前角色。");
        }

        private static bool Finite(Vector3 value) => !float.IsNaN(value.x) && !float.IsInfinity(value.x)
            && !float.IsNaN(value.y) && !float.IsInfinity(value.y) && !float.IsNaN(value.z) && !float.IsInfinity(value.z);
    }
}
