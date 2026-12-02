using System;
using System.IO;
using System.Linq;
using LittleGame.Client.Battle;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using KabuUnityMcp.Editor.Extensions;

namespace LittleGame.Client.Editor
{
    internal static class SkillProductionBuilder
    {
        internal const string Manifest = "Reports/Skills/20261202-production/authoring-manifest.json";

        [MenuItem("Little Game/Skills/Prepare Existing Hero Timelines")]
        private static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            const string bindingPath = "Assets/Package_Unit/Skill/Base/UnitSkillBindings.json";
            var table = JObject.Parse(File.ReadAllText(bindingPath));
            var bindings = (JArray)table["Bindings"];
            // Freeze the source list: newly appended overrides must not become another hero's template.
            var sourceBindings = bindings.Select(b => b.ToObject<UnitSkillBindingItem>()).ToArray();
            var skills = File.ReadAllLines("Assets/LittleGame/Resources/BattleTables/skills.csv").Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split(',')).ToDictionary(row => row[0]);
            var rows = new JArray();
            foreach (var unit in File.ReadAllLines("Assets/LittleGame/Resources/BattleTables/units.csv").Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split(',')).Where(row => row[4] == "Hero"))
            {
                string address = unit[5] + "/" + unit[5];
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Package_Unit/Low/Base/" + address + ".prefab");
                if (!prefab) throw new InvalidOperationException("Missing hero: " + address);
                var animator = prefab.GetComponentInChildren<Animator>(true);
                for (int slot = 0; slot <= 3; slot++)
                {
                    var skill = slot == 0 ? null : skills[unit[16 + slot]];
                    string skillId = skill == null ? "" : skill[0];
                    string kind = skill == null ? unit[16] : skill[7];
                    var row = new JObject { ["heroId"] = unit[0], ["name"] = unit[1], ["slot"] = slot,
                        ["skillId"] = slot == 0 ? "BasicAttack" : skillId, ["skillName"] = slot == 0 ? "普攻" : skill[1],
                        ["address"] = address, ["manualReviewRequired"] = true };
                    if (string.IsNullOrEmpty(kind)) { row["passive"] = true; rows.Add(row); continue; }
                    string trigger = slot == 0 ? "BasicAttack" : "Skill";
                    var source = sourceBindings.Where(b => b.MatchScore(kind, trigger, Math.Max(1, slot), unit[0], skillId) >= 0)
                        .OrderByDescending(b => b.MatchScore(kind, trigger, Math.Max(1, slot), unit[0], skillId)).First();
                    // Keep the two individually calibrated Knight timelines intact.
                    bool calibrated = unit[0] == "Knight" && slot <= 1;
                    string id = calibrated ? source.TimelineId : "hero_" + unit[0].ToLowerInvariant() + "_" + (slot == 0 ? "basic" : skillId.ToLowerInvariant());
                    string path = "Assets/Package_Unit/Timeline/Base/" + id + ".json";
                    if (!File.Exists(path))
                    {
                        var config = JObject.Parse(File.ReadAllText("Assets/Package_Unit/Timeline/Base/" + source.TimelineId + ".json"));
                        config = JObject.Parse(config.ToString().Replace(source.TimelineId, id));
                        config["TimelineId"] = id; config["Description"] = unit[1] + " · " + (slot == 0 ? "普攻" : skill[1]);
                        config["PreviewCasterAddress"] = address;
                        // Include full animation and projectile/effect tails; runtime measures moving projectile duration.
                        config["DurationBindClipKey"] = "";
                        var parsed = TimelineJsonUtil.FromJson(config.ToString());
                        var schedule = new TimelineSchedule(parsed);
                        foreach (var clip in ((JArray)config["Clips"]).OfType<JObject>().Where(c => (int)c["Type"] == (int)TimelineClipType.PlayAnimator))
                        {
                            string state = (string)clip["ParamName"];
                            float raw = TimelineAnimatorTrack.MeasureDuration(animator, state, (float?)clip["AnimatorStateSpeed"] ?? 1);
                            if (raw <= 0) throw new InvalidOperationException(unit[0] + ": missing animation " + state);
                            float freeze = parsed.Clips.OfType<TimelineClipHitStopConfig>().Where(s => s.Subject == TimelineUnitSubjectType.Caster && schedule.GetStart(s) < raw).Sum(s => s.Duration);
                            clip["PrefabPath"] = address;
                            clip["Duration"] = raw + ((bool?)clip["AffectedByHitStop"] == true ? freeze : 0);
                        }
                        TimelinePlayback.Validate(TimelineJsonUtil.FromJson(config.ToString()));
                        File.WriteAllText(path, config + "\n");
                    }
                    if (!calibrated && !bindings.OfType<JObject>().Any(b => (string)b["UnitId"] == unit[0] && ((string)b["SkillId"] ?? "") == skillId && (string)b["Trigger"] == trigger))
                        bindings.Add(JObject.FromObject(new UnitSkillBindingItem { UnitKind = kind, UnitId = unit[0], SkillId = skillId,
                            Trigger = trigger, MinStar = Math.Max(1, slot), TimelineId = id, Note = "独立角色技能；参数承接旧规则，待人工精调" }));
                    row["timelineId"] = id; row["path"] = path; row["sourceTimelineId"] = source.TimelineId;
                    row["calibratedKnightBaseline"] = calibrated; rows.Add(row);
                }
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Manifest));
            File.WriteAllText(Manifest, rows.ToString());
            File.WriteAllText(bindingPath, table + "\n");
            AssetDatabase.Refresh();
        }
    }

    internal sealed class SkillProductionWindow : EditorWindow
    {
        private Vector2 scroll;
        private void OnEnable() => minSize = new Vector2(640, 380);
        [MenuItem("Little Game/Skills/角色技能生产台")]
        private static void Open() => GetWindow<SkillProductionWindow>("角色技能生产台");
        private void OnGUI()
        {
            EditorGUILayout.HelpBox("每名角色独立普攻和主动技能。现有技能模板待人工调整；被动在配表中编辑。点击技能打开原技能编辑器，未保存草稿会阻止切换。", MessageType.Info);
            if (!File.Exists(SkillProductionBuilder.Manifest)) { EditorGUILayout.LabelField("请先执行 Prepare Existing Hero Timelines"); return; }
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var group in JArray.Parse(File.ReadAllText(SkillProductionBuilder.Manifest)).OfType<JObject>().GroupBy(r => (string)r["heroId"]))
            {
                EditorGUILayout.LabelField((string)group.First()["name"] + "  [" + group.Key + "]", EditorStyles.boldLabel);
                foreach (var row in group)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("槽" + row["slot"] + "  " + row["skillName"], GUILayout.Width(180));
                    if ((bool?)row["passive"] == true)
                    {
                        if (GUILayout.Button("打开被动配表")) AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/LittleGame/Resources/BattleTables/skills.csv"));
                    }
                    else if (GUILayout.Button("编辑 " + row["timelineId"]))
                    {
                        var host = McpSkillEditorHostRegistry.Current;
                        if (host == null) { EditorUtility.DisplayDialog("未打开技能", "技能编辑器尚未注册，请等待编译完成。", "知道了"); }
                        else
                        {
                            host.Open();
                            var result = host.Load((string)row["timelineId"]);
                            if (!result.Ok) EditorUtility.DisplayDialog("未切换技能", result.Error, "知道了");
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                }
                EditorGUILayout.Space();
            }
            EditorGUILayout.EndScrollView();
        }
    }
}
