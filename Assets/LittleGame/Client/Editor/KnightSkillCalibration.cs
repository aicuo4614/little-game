using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    internal static class KnightSkillCalibration
    {
        private const string Output = "Reports/Skills/20261202-knight";

        [MenuItem("Little Game/Skills/Validate Knight Skill Playback")]
        private static void ValidatePlayback()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            var rows = new JArray();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Package_Unit/Low/Base/Knight/Knight.prefab");
            foreach (string action in new[] { "Attack", "ShieldStrike" })
            {
                var root = UnityEngine.Object.Instantiate(prefab);
                var reference = UnityEngine.Object.Instantiate(prefab);
                TimelinePlayback playback = null;
                try
                {
                    var animator = root.GetComponentInChildren<Animator>();
                    var clip = TimelineAnimatorTrack.FindClip(animator, action);
                    float hit = action == "Attack" ? 0.18f : 0.30f;
                    float freeze = action == "Attack" ? 0.035f : 0.05f;
                    float raw = clip.length / 1.5f;
                    var config = new TimelineConfig { TimelineId = "knight_pose_check", DurationBindClipKey = "anim" };
                    config.Clips.Add(new TimelineClipPlayAnimatorConfig { Type = TimelineClipType.PlayAnimator, ClipKey = "anim", ParamName = action, AnimatorStateSpeed = 1.5f, AffectedByHitStop = true, Duration = raw });
                    config.Clips.Add(new TimelineClipHitStopConfig { Type = TimelineClipType.HitStop, ClipKey = "stop", StartTime = hit, Duration = freeze });
                    var actor = new BattleUnitTimelineActor(root.transform, root.transform, animator, () => Vector3.right, _ => null);
                    var actors = new List<BattleUnitTimelineActor> { actor };
                    playback = new TimelinePlayback(config, new TimelinePlaybackContext { Resolve = (_, __, ___) => actors, AllActors = () => actors, DespawnEffect = _ => { } });
                    foreach (float time in new[] { hit - 0.01f, hit + freeze * 0.5f, 0.45f, raw + freeze - 0.001f })
                    {
                        playback.Player.Seek(time);
                        float expectedTime = time - Mathf.Clamp(time - hit, 0f, freeze);
                        clip.SampleAnimation(reference, expectedTime * 1.5f);
                        float error = 0f;
                        foreach (var transform in root.GetComponentsInChildren<Transform>())
                        {
                            var path = AnimationUtility.CalculateTransformPath(transform, root.transform);
                            var other = path.Length == 0 ? reference.transform : reference.transform.Find(path);
                            error = Mathf.Max(error, Vector3.Distance(transform.localPosition, other.localPosition), Quaternion.Angle(transform.localRotation, other.localRotation) / 180f);
                        }
                        if (error > 0.001f) throw new InvalidOperationException($"{action}@{time}: pose error {error}");
                        rows.Add(new JObject { ["action"] = action, ["globalTime"] = time, ["expectedAnimationTime"] = expectedTime, ["maxPoseError"] = error, ["duration"] = playback.Player.Duration });
                    }
                    if (Mathf.Abs(playback.Player.Duration - raw - freeze) > 0.0001f) throw new InvalidOperationException("Incomplete recovery");
                }
                finally
                {
                    playback?.Player.Stop();
                    UnityEngine.Object.DestroyImmediate(root); UnityEngine.Object.DestroyImmediate(reference);
                }
            }
            Directory.CreateDirectory(Output);
            File.WriteAllText(Output + "/runtime-pose-validation.json", rows.ToString());
        }
        internal static void EnsureShieldStrike(AnimatorController controller)
        {
            const string path = "Assets/LittleGame/Art/UnitGenerated/Clips/Knight_ShieldStrike.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (!clip)
            {
                var source = AssetDatabase.LoadAllAssetsAtPath("Assets/LittleGame/Art/UnitSources/KayKit/Animation/Rig_Medium_CombatMelee.fbx")
                    .OfType<AnimationClip>().Single(c => c.name == "Melee_Block_Attack");
                clip = UnityEngine.Object.Instantiate(source); clip.name = "Knight_ShieldStrike"; clip.legacy = false;
                var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = false;
                AnimationUtility.SetAnimationClipSettings(clip, settings); AnimationUtility.SetAnimationEvents(clip, Array.Empty<AnimationEvent>());
                AssetDatabase.CreateAsset(clip, path);
            }
            var machine = controller.layers[0].stateMachine;
            var state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == "ShieldStrike") ?? machine.AddState("ShieldStrike");
            state.motion = clip; state.speed = 1.5f; EditorUtility.SetDirty(controller);
        }

        [MenuItem("Little Game/Skills/Prepare Knight Skill Calibration")]
        private static void Prepare()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            Directory.CreateDirectory(Output);
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/LittleGame/Art/UnitGenerated/Controllers/Knight.controller");
            if (!File.Exists(Output + "/Knight.controller-before.txt")) File.Copy(AssetDatabase.GetAssetPath(controller), Output + "/Knight.controller-before.txt");
            EnsureShieldStrike(controller); AssetDatabase.SaveAssets();
            var data = new JArray();
            foreach (string action in new[] { "Attack", "ShieldStrike" })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Package_Unit/Low/Base/Knight/Knight.prefab");
                var root = UnityEngine.Object.Instantiate(prefab);
                try
                {
                    root.transform.rotation = Quaternion.Euler(0, 90, 0);
                    var body = root.GetComponentsInChildren<Renderer>().Where(r => !KayKitEquipment.IsEquipment(r.transform)).ToArray();
                    var bounds = ExpansionCharacterTrials.BoundsOf(body);
                    root.transform.localScale *= 1.18f / bounds.size.y;
                    var clip = controller.animationClips.Single(c => c.name == "Knight_" + action);
                    var weapon = root.GetComponentsInChildren<Transform>().Single(t => t.name == (action == "Attack" ? "Equipped_sword_1handed" : "Equipped_shield_badge_color"));
                    var mesh = weapon.GetComponentInChildren<MeshFilter>();
                    var rows = new JArray();
                    float duration = clip.length / 1.5f;
                    for (int frame = 0; frame <= Mathf.CeilToInt(duration * 60); frame++)
                    {
                        float time = Mathf.Min(duration, frame / 60f);
                        clip.SampleAnimation(root, time * 1.5f);
                        var vertices = mesh.sharedMesh.vertices.Select(v => mesh.transform.TransformPoint(v)).ToArray();
                        var tip = vertices.OrderByDescending(v => Vector3.Distance(v, weapon.position)).First();
                        rows.Add(new JObject { ["time"] = time, ["tip"] = new JArray(tip.x, tip.y, tip.z),
                            ["forwardEdge"] = vertices.Max(v => v.x), ["grip"] = new JArray(weapon.position.x, weapon.position.y, weapon.position.z) });
                    }
                    data.Add(new JObject { ["action"] = action, ["clip"] = AssetDatabase.GetAssetPath(clip),
                        ["sourceLength"] = clip.length, ["speed"] = 1.5f, ["wallDurationWithoutHitstop"] = duration, ["samples"] = rows });
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            File.WriteAllText(Output + "/weapon-motion-probe.json", data.ToString());
        }
    }
}
