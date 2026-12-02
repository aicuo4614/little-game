using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using LittleGame.Client.Battle;

namespace LittleGame.Client.Editor
{
    /// <summary>Audits actual recruitable heroes against shared battle bindings; never edits assets.</summary>
    internal static class SkillProductionAudit
    {
        [MenuItem("Little Game/Skills/Audit Production Bindings")]
        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            var bindings = (JArray)JObject.Parse(File.ReadAllText("Assets/Package_Unit/Skill/Base/UnitSkillBindings.json"))["Bindings"];
            var skills = File.ReadAllLines("Assets/LittleGame/Resources/BattleTables/skills.csv").Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split(',')).ToDictionary(row => row[0]);
            var rows = new JArray();
            foreach (var unit in File.ReadAllLines("Assets/LittleGame/Resources/BattleTables/units.csv").Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split(',')).Where(row => row[4] == "Hero"))
            {
                string address = unit[5] + "/" + unit[5];
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Package_Unit/Low/Base/" + address + ".prefab");
                var animator = prefab ? prefab.GetComponentInChildren<Animator>(true) : null;
                for (int slot = 0; slot <= 3; slot++)
                {
                    string[] skill = slot == 0 ? null : skills[unit[16 + slot]];
                    string timing = slot == 0 ? unit[16] : skill[7];
                    if (string.IsNullOrEmpty(timing))
                    {
                        rows.Add(new JObject { ["heroId"] = unit[0], ["slot"] = slot, ["skillId"] = skill[0], ["passive"] = true, ["runtimeVerified"] = false });
                        continue;
                    }
                    string trigger = slot == 0 ? "BasicAttack" : "Skill";
                    string skillId = slot == 0 ? "" : skill[0];
                    var binding = bindings.Select(b => b.ToObject<UnitSkillBindingItem>())
                        .Where(b => b.MatchScore(timing, trigger, Math.Max(1, slot), unit[0], skillId) >= 0)
                        .OrderByDescending(b => b.MatchScore(timing, trigger, Math.Max(1, slot), unit[0], skillId)).FirstOrDefault();
                    var row = new JObject { ["heroId"] = unit[0], ["slot"] = slot, ["skillId"] = slot == 0 ? "BasicAttack" : skill[0],
                        ["timing"] = timing, ["runtimeAddress"] = address, ["runtimeVerified"] = false };
                    if (binding == null) { row["error"] = "Missing explicit binding"; rows.Add(row); continue; }
                    string id = binding.TimelineId;
                    var config = TimelineJsonUtil.FromJson(File.ReadAllText("Assets/Package_Unit/Timeline/Base/" + id + ".json"));
                    row["timelineId"] = id;
                    row["previewAddress"] = config.PreviewCasterAddress;
                    row["previewMatchesRuntime"] = config.PreviewCasterAddress == address;
                    var clips = new JArray();
                    foreach (var anim in config.Clips.OfType<TimelineClipPlayAnimatorConfig>())
                    {
                        float raw = TimelineAnimatorTrack.MeasureDuration(animator, anim.ParamName, anim.AnimatorStateSpeed);
                        var schedule = new TimelineSchedule(config);
                        float freeze = config.Clips.OfType<TimelineClipHitStopConfig>()
                            .Where(stop => stop.Subject == TimelineUnitSubjectType.Caster && schedule.GetStart(stop) < raw)
                            .Sum(stop => stop.Duration);
                        clips.Add(new JObject { ["key"] = anim.ClipKey, ["state"] = anim.ParamName, ["speed"] = anim.AnimatorStateSpeed,
                            ["configuredDuration"] = anim.Duration, ["actualRawDuration"] = raw, ["actualDisplayDuration"] = raw + (anim.AffectedByHitStop ? freeze : 0),
                            ["animationExists"] = raw > 0, ["prefabMatchesRuntime"] = anim.PrefabPath == address });
                    }
                    row["animations"] = clips; rows.Add(row);
                }
            }
            Directory.CreateDirectory("Reports/Skills/20261202-production");
            File.WriteAllText("Reports/Skills/20261202-production/binding-audit.json", rows.ToString());
        }
    }
}
