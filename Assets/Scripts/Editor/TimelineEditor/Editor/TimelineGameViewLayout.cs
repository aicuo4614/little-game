using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>技能编辑器的临时 GameView 尺寸，SessionState 跨脚本重载保留恢复信息。</summary>
internal static class TimelineGameViewLayout
{
    private const string StateKey = "LittleGame.SkillEditor.GameViewLayout";
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly Assembly EditorAssembly = typeof(EditorWindow).Assembly;
    private static readonly Type GameViewType = EditorAssembly.GetType("UnityEditor.GameView");

    [Serializable] private sealed class SavedSize
    {
        public int group, index, width, height, kind;
        public string label;
    }

    internal static bool Active => !string.IsNullOrEmpty(SessionState.GetString(StateKey, ""));

    private static object Sizes()
    {
        var type = EditorAssembly.GetType("UnityEditor.GameViewSizes");
        return typeof(ScriptableSingleton<>).MakeGenericType(type).GetProperty("instance").GetValue(null);
    }

    private static object Group(int? groupId = null)
    {
        var sizes = Sizes();
        var type = sizes.GetType();
        var current = type.GetProperty("currentGroupType", Flags).GetValue(sizes);
        var key = groupId.HasValue ? Enum.ToObject(current.GetType(), groupId.Value) : current;
        return type.GetMethod("GetGroup").Invoke(sizes, new[] { key });
    }

    private static object Size(object group, int index) => group.GetType().GetMethod("GetGameViewSize").Invoke(group, new object[] { index });
    private static int Count(object group) => (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null);
    private static int Number(object size, string name) => Convert.ToInt32(size.GetType().GetProperty(name, Flags).GetValue(size));
    private static EditorWindow Window() => EditorWindow.GetWindow(GameViewType, false, null, false);

    private static int SelectSize(object group, SavedSize saved)
    {
        int count = Count(group);
        for (int i = 0; i < count; i++)
        {
            var size = Size(group, i);
            if (Number(size, "width") == saved.width && Number(size, "height") == saved.height && Number(size, "sizeType") == saved.kind)
                return i;
        }
        var sizeType = EditorAssembly.GetType("UnityEditor.GameViewSize");
        var kindType = EditorAssembly.GetType("UnityEditor.GameViewSizeType");
        var created = Activator.CreateInstance(sizeType, Flags, null,
            new object[] { Enum.ToObject(kindType, saved.kind), saved.width, saved.height, saved.label }, null);
        group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { created });
        return count;
    }

    internal static void Enter()
    {
        var window = Window();
        var group = Group();
        var selected = GameViewType.GetProperty("selectedSizeIndex", Flags);
        if (!Active)
        {
            int index = (int)selected.GetValue(window);
            var size = Size(group, index);
            var sizes = Sizes();
            var saved = new SavedSize
            {
                group = Convert.ToInt32(sizes.GetType().GetProperty("currentGroupType", Flags).GetValue(sizes)),
                index = index, width = Number(size, "width"), height = Number(size, "height"), kind = Number(size, "sizeType"),
                label = (string)size.GetType().GetProperty("baseText", Flags).GetValue(size)
            };
            SessionState.SetString(StateKey, JsonUtility.ToJson(saved));
        }
        var kind = EditorAssembly.GetType("UnityEditor.GameViewSizeType");
        var landscape = new SavedSize { width = 960, height = 540, kind = Convert.ToInt32(Enum.Parse(kind, "FixedResolution")), label = "Skill Editor Landscape" };
        selected.SetValue(window, SelectSize(group, landscape));
        window.Repaint();
    }

    internal static void Restore()
    {
        if (!Active) return;
        var saved = JsonUtility.FromJson<SavedSize>(SessionState.GetString(StateKey, ""));
        var group = Group(saved.group);
        // 原索引仍匹配时原样恢复，兼容同尺寸但不同名称的自定义选项。
        int index = saved.index;
        if (index < 0 || index >= Count(group) || Number(Size(group, index), "width") != saved.width
            || Number(Size(group, index), "height") != saved.height || Number(Size(group, index), "sizeType") != saved.kind)
            index = SelectSize(group, saved);
        var window = Window();
        var sizes = Sizes();
        int currentGroup = Convert.ToInt32(sizes.GetType().GetProperty("currentGroupType", Flags).GetValue(sizes));
        if (currentGroup == saved.group) GameViewType.GetProperty("selectedSizeIndex", Flags).SetValue(window, index);
        SessionState.EraseString(StateKey);
        window.Repaint();
    }

    internal static object Status()
    {
        var windows = Resources.FindObjectsOfTypeAll(GameViewType);
        if (windows.Length == 0) return new { temporaryLandscape = Active, windowOpen = false };
        var window = windows[0];
        int index = (int)GameViewType.GetProperty("selectedSizeIndex", Flags).GetValue(window);
        var size = Size(Group(), index);
        return new { temporaryLandscape = Active, windowOpen = true, selectedIndex = index,
            width = Number(size, "width"), height = Number(size, "height"), kind = Number(size, "sizeType"),
            restore = Active ? JsonUtility.FromJson<SavedSize>(SessionState.GetString(StateKey, "")) : null };
    }
}
