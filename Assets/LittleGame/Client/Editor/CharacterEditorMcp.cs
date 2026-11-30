using System;
using System.Linq;
using KabuUnityMcp.Editor.Extensions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    [InitializeOnLoad]
    public sealed class CharacterEditorMcp : IMcpExtension
    {
        private static readonly CharacterEditorMcp Instance = new CharacterEditorMcp();
        static CharacterEditorMcp()
        {
            McpExtensionRegistry.Register(Instance);
            AssemblyReloadEvents.beforeAssemblyReload += () => McpExtensionRegistry.Unregister(Instance);
        }

        public string Id => "little-game.character-editor";
        public string Version => "1.1.0";
        public string Description => "角色绑点编辑器，共用 Prefab Stage、Undo 和保存恢复逻辑。";
        public string UnavailableReason => EditorApplication.isPlayingOrWillChangePlaymode ? "退出 Play 后编辑角色绑点。" : null;
        private const string Path = "'prefabPath':{'type':'string'}";
        private const string Revision = "'revision':{'type':'string'}";
        private const string Vector = "{'type':'array','items':{'type':'number'},'minItems':3,'maxItems':3}";
        private static JObject Schema(string properties = "", string required = "") => JObject.Parse(
            "{'type':'object','properties':{" + properties + "},'required':[" + required + "],'additionalProperties':false}");

        public McpExtensionOperation[] Operations => new[]
        {
            new McpExtensionOperation("catalog", "实体绑点类型、角色预制体列表和操作说明。", true, Schema()),
            new McpExtensionOperation("open", "打开角色窗口与指定 UnitPackage 预制体。已有未保存预制体时拒绝切换。", false, Schema(Path, "'prefabPath'")),
            new McpExtensionOperation("read", "读取当前角色、revision、绑定路径/父级局部与角色空间位置、骨架及动画。hierarchy 可按名字筛选与分页。", true,
                Schema("'nameContains':{'type':'string'},'offset':{'type':'integer','minimum':0},'limit':{'type':'integer','minimum':1,'maximum':200}")),
            new McpExtensionOperation("edit", "修改当前角色缓冲区。bind 指定 targetPath，create 指定 parentPath，move 对已绑定点改父级和局部 position/euler，remove 解除，auto 补齐。空路径代表角色根。支持 Undo，需另调 save。", false,
                Schema(Path + "," + Revision + ",'action':{'type':'string','enum':['bind','create','move','remove','auto']},'nodeType':{'type':'string'},'targetPath':{'type':'string'},'parentPath':{'type':'string'},'position':" + Vector + ",'positionSpace':{'type':'string','enum':['parent','character']},'euler':" + Vector, "'prefabPath','revision','action'")),
            new McpExtensionOperation("save", "校验并保存预制体与绑点恢复 JSON，供预览、实战和资源重建共用。", false, Schema(Path + "," + Revision, "'prefabPath','revision'")),
            new McpExtensionOperation("undo", "撤销最近一次 Unity 编辑操作，返回当前角色状态。", false, Schema(Path + "," + Revision, "'prefabPath','revision'")),
            new McpExtensionOperation("capture", "隔离采样当前缓冲区的动画，拍摄正面/侧面 PNG 与绑点投影 JSON，返回路径与采样坐标供标注。不会把动画姿势写回角色。clip 为动画名，空为当前默认姿势。", false,
                Schema(Path + ",'clip':{'type':'string'},'time':{'type':'number','minimum':0},'yaw':{'type':'number'},'label':{'type':'string'}", "'prefabPath'"))
        };

        public McpHostResult Execute(string operation, JObject args)
        {
            try
            {
                if (operation == "catalog") return McpHostResult.Success(new
                {
                    prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { UnitAssetBuilder.PackageUnitRoot })
                        .Select(AssetDatabase.GUIDToAssetPath).OrderBy(x => x),
                    nodeTypes = Enum.GetValues(typeof(UnitNodeType)).Cast<UnitNodeType>().Where(CharacterNodePersistence.IsPhysical).Select(x => x.ToString()),
                    save = "edit -> read revision -> save。位置为父骨骼局部坐标，单位米。"
                });
                if (operation == "open")
                {
                    string path = (string)args["prefabPath"];
                    if (path == null || !path.StartsWith(UnitAssetBuilder.PackageUnitRoot + "/", StringComparison.Ordinal))
                        throw new ArgumentException("只支持当前 UnitPackage 标准角色预制体。");
                    CharacterEditorWindow.OpenPrefab(path);
                }
                var stage = PrefabStageUtility.GetCurrentPrefabStage();
                var unit = stage != null ? stage.prefabContentsRoot.GetComponent<UnitMono>() : null;
                if (!unit) throw new InvalidOperationException("请先 open 带 UnitMono 的角色。");
                if (args["prefabPath"] != null && (string)args["prefabPath"] != stage.assetPath)
                    throw new InvalidOperationException("当前角色已变更，请重新读取。");
                if (args["revision"] != null && (string)args["revision"] != GetRevision(unit))
                    throw new InvalidOperationException("编辑版本已变化，请重新 read。");
                switch (operation)
                {
                    case "edit": Edit(unit, args); break;
                    case "save": CharacterNodePersistence.Save(unit, stage.assetPath); break;
                    case "undo":
                        // 先释放 Inspector 对即将销毁的新增节点和列表项的绑定。
                        Selection.activeObject = null;
                        ActiveEditorTracker.sharedTracker.ForceRebuild();
                        Undo.PerformUndo();
                        Selection.activeGameObject = unit.gameObject;
                        ActiveEditorTracker.sharedTracker.ForceRebuild();
                        break;
                    case "capture": return McpHostResult.Success(CharacterBindingCapture.Capture(unit,
                        (string)args["clip"], (float?)args["time"] ?? 0, (float?)args["yaw"] ?? 0, (string)args["label"]));
                    case "catalog": case "open": case "read": break;
                    default: throw new ArgumentException("未知操作 " + operation);
                }
                return McpHostResult.Success(Read(unit, stage.assetPath, args));
            }
            catch (Exception exception) { return McpHostResult.Fail(exception.Message); }
        }

        private static void Edit(UnitMono unit, JObject args)
        {
            string action = (string)args["action"];
            if (action == "auto") { CharacterBindingOperations.AutoBind(unit); return; }
            if (!Enum.TryParse((string)args["nodeType"], out UnitNodeType type) || !CharacterNodePersistence.IsPhysical(type))
                throw new ArgumentException("nodeType 必须是实体绑点枚举。");
            switch (action)
            {
                case "bind": CharacterBindingOperations.Bind(unit, type, Find(unit, (string)args["targetPath"])); break;
                case "create":
                    CharacterBindingOperations.Create(unit, type, Find(unit, (string)args["parentPath"]));
                    break;
                case "move":
                    var node = unit.FindNodeTransform(type);
                    if (!node) throw new ArgumentException("当前类型未绑定。");
                    var parent = args["parentPath"] == null ? node.parent : Find(unit, (string)args["parentPath"]);
                    var position = Vec(args["position"], node.localPosition);
                    string space = (string)args["positionSpace"] ?? "parent";
                    if (space != "parent" && space != "character") throw new ArgumentException("未知位置坐标系。");
                    if (space == "character" && args["position"] != null)
                        position = parent.InverseTransformPoint(unit.transform.TransformPoint(position));
                    CharacterBindingOperations.Move(unit, node, parent, position, Vec(args["euler"], node.localEulerAngles));
                    break;
                case "remove": CharacterBindingOperations.Remove(unit, type); break;
                default: throw new ArgumentException("未知编辑动作。");
            }
        }

        private static Vector3 Vec(JToken token, Vector3 fallback)
        {
            if (token == null) return fallback;
            if (!(token is JArray array) || array.Count != 3) throw new ArgumentException("向量必须为三项数组。");
            return new Vector3((float)array[0], (float)array[1], (float)array[2]);
        }

        private static Transform Find(UnitMono unit, string path)
        {
            if (path == null) throw new ArgumentException("请指定节点路径，角色根使用空字符串。");
            var node = path.Length == 0 ? unit.transform : unit.transform.Find(path);
            if (!node) throw new ArgumentException("找不到节点 " + path);
            return node;
        }

        private static string GetRevision(UnitMono unit) => Hash128.Compute(EditorJsonUtility.ToJson(unit)
            + string.Join("|", unit.GetComponentsInChildren<Transform>(true).Select(x =>
                AnimationUtility.CalculateTransformPath(x, unit.transform) + JsonUtility.ToJson(new TransformState(x))))).ToString();

        [Serializable] private sealed class TransformState
        {
            public Vector3 position, scale;
            public Quaternion rotation;
            public TransformState(Transform node) { position = node.localPosition; rotation = node.localRotation; scale = node.localScale; }
        }

        internal static object Point(Transform node, Transform root) => node == null ? null : new
        {
            path = AnimationUtility.CalculateTransformPath(node, root),
            parentPath = node == root ? null : AnimationUtility.CalculateTransformPath(node.parent, root),
            parentPosition = node == root ? null : Array(root.InverseTransformPoint(node.parent.position)),
            localPosition = Array(node.localPosition), localEuler = Array(node.localEulerAngles),
            position = Array(root.InverseTransformPoint(node.position))
        };
        internal static float[] Array(Vector3 value) => new[] { value.x, value.y, value.z };

        private static object Read(UnitMono unit, string path, JObject args)
        {
            string filter = (string)args["nameContains"] ?? "";
            var nodes = unit.GetComponentsInChildren<Transform>(true).Where(x => x.name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            var animator = unit.GetComponentInChildren<Animator>();
            return new
            {
                project = Application.dataPath, prefabPath = path, revision = GetRevision(unit),
                dirty = unit.gameObject.scene.isDirty,
                bindings = unit.UnitNodeDatas.Select(x => new { nodeType = x.UnitNodeType.ToString(), node = Point(x.UnitNodeTrans, unit.transform) }),
                hierarchyTotal = nodes.Length,
                hierarchy = nodes.Skip(Math.Max(0, (int?)args["offset"] ?? 0)).Take(Mathf.Clamp((int?)args["limit"] ?? 100, 1, 200)).Select(x => new { x.name, node = Point(x, unit.transform) }),
                meshes = unit.GetComponentsInChildren<Renderer>().Select(x => new
                {
                    x.name, path = AnimationUtility.CalculateTransformPath(x.transform, unit.transform),
                    center = Array(unit.transform.InverseTransformPoint(x.bounds.center)), size = Array(x.bounds.size),
                    meshBounds = x is SkinnedMeshRenderer skin ? skin.sharedMesh.bounds.ToString() : x.GetComponent<MeshFilter>()?.sharedMesh.bounds.ToString(),
                    right = Array(unit.transform.InverseTransformDirection(x.transform.right)),
                    up = Array(unit.transform.InverseTransformDirection(x.transform.up)), forward = Array(unit.transform.InverseTransformDirection(x.transform.forward))
                }),
                animations = animator && animator.runtimeAnimatorController ? animator.runtimeAnimatorController.animationClips.Distinct().Select(x => new { x.name, x.length, path = AssetDatabase.GetAssetPath(x) }).ToArray() : null
            };
        }
    }
}
