using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    internal static class FullRosterAuthoringValidation
    {
        [MenuItem("Little Game/Skills/Validate Full Roster Authoring")]
        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first");
            string report = FullRosterSkillProduction.Report;
            Directory.CreateDirectory(report + "/images");
            var rows = new JArray();
            foreach (JObject item in JArray.Parse(File.ReadAllText(report + "/manifest.json")))
            {
                var row = new JObject { ["id"] = item["id"], ["status"] = item["status"] }; rows.Add(row);
                if ((string)item["status"] == "blocked") continue;
                var preview = ExpansionCharacterTrials.Preview(false);
                try
                {
                    string path = "Assets/Package_Unit/Low/Base/" + item["address"] + ".prefab";
                    var root = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path)); preview.AddSingleGO(root);
                    var mono = root.GetComponent<UnitMono>();
                    var animator = mono.Animator;
                    var actions = new JArray(); row["actions"] = actions;
                    row["nodeCount"] = mono.UnitNodeDatas.Count;
                    row["humanoid"] = animator.isHuman;
                    row["avatarValid"] = animator.avatar && animator.avatar.isValid;
                    row["materials"] = new JArray(root.GetComponentsInChildren<Renderer>().Where(r => !(r is ParticleSystemRenderer))
                        .SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.shader.name).Distinct());
                    foreach (string state in new[] { "Idle", "Walk", "Attack" })
                    {
                        var clip = TimelineAnimatorTrack.FindClip(animator, state);
                        if (!clip) throw new InvalidOperationException("Missing " + state);
                        var transforms = animator.GetComponentsInChildren<Transform>(true);
                        var poses = new System.Collections.Generic.HashSet<string>();
                        var missing = AnimationUtility.GetCurveBindings(clip).Where(b => b.type != typeof(Animator) && b.path.Length > 0 && !animator.transform.Find(b.path))
                            .Select(b => b.path).Distinct().ToArray();
                        float maxHeight = 0, minFloor = float.PositiveInfinity;
                        for (int i = 0; i <= 6; i++)
                        {
                            float time = Mathf.Min(clip.length, i * .1f);
                            clip.SampleAnimation(animator.gameObject, time);
                            poses.Add(string.Join(";", transforms.Select(t => t.localPosition.ToString("F4") + t.localRotation.ToString("F4"))));
                            var bounds = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(root));
                            maxHeight = Mathf.Max(maxHeight, bounds.size.y); minFloor = Mathf.Min(minFloor, bounds.min.y);
                        }
                        float captureTime = state == "Attack" ? Mathf.Min(.30f, clip.length * .4f) : Mathf.Min(.2f, clip.length * .3f);
                        clip.SampleAnimation(animator.gameObject, captureTime);
                        var current = ExpansionCharacterTrials.BoundsOf(ExpansionCharacterTrials.Visible(root));
                        var target = current.center;
                        preview.camera.orthographicSize = Mathf.Max(current.size.y * .75f, current.size.x * .8f, .65f);
                        preview.camera.transform.position = target + new Vector3(.25f, .5f, 1).normalized * 4;
                        preview.camera.transform.LookAt(target);
                        string image = report + "/images/" + item["id"] + "-" + state + ".png";
                        ExpansionCharacterTrials.Save(preview, 360, 440, image);
                        actions.Add(new JObject { ["state"] = state, ["clip"] = AssetDatabase.GetAssetPath(clip), ["length"] = clip.length,
                            ["differentPoses"] = poses.Count, ["missingGenericPaths"] = new JArray(missing), ["maxHeight"] = maxHeight, ["minFloor"] = minFloor, ["image"] = image });
                    }
                    var skills = (JArray)item["skills"];
                    foreach (JObject skill in skills.Where(s => (bool?)s["passive"] != true))
                    {
                        var config = TimelineJsonUtil.FromJson(File.ReadAllText((string)skill["path"])); TimelinePlayback.Validate(config);
                        if (config.PreviewCasterAddress != (string)item["address"]) throw new InvalidOperationException("Caster address mismatch");
                    }
                    row["configurationValid"] = true;
                    row["motionDetected"] = actions.OfType<JObject>().All(a => (int)a["differentPoses"] > 1);
                    row["animationBindingsValid"] = actions.OfType<JObject>().All(a => !((JArray)a["missingGenericPaths"]).Any());
                    var continuous = new JArray(); row["continuousPlayback"] = continuous;
                    animator.enabled = true;
                    foreach (string state in new[] { "Idle", "Walk", "Attack" })
                    {
                        var clip = TimelineAnimatorTrack.FindClip(animator, state);
                        animator.Rebind(); animator.Play(state, 0, 0); animator.Update(0);
                        var poses = new System.Collections.Generic.HashSet<string>();
                        var transforms = animator.GetComponentsInChildren<Transform>(true);
                        int frames = Mathf.CeilToInt(Mathf.Max(.7f, clip.length) * 30);
                        var start = root.transform.position;
                        for (int i = 0; i <= frames; i++)
                        {
                            poses.Add(string.Join(";", transforms.Select(t => t.localPosition.ToString("F4") + t.localRotation.ToString("F4"))));
                            animator.Update(1f / 30);
                        }
                        continuous.Add(new JObject { ["state"] = state, ["frames"] = frames + 1, ["differentPoses"] = poses.Count,
                            ["rootWorldDrift"] = Vector3.Distance(start, root.transform.position), ["method"] = "Animator.Play + Animator.Update at 30 Hz, one full clip minimum" });
                    }
                    row["continuousMotionDetected"] = continuous.OfType<JObject>().All(a => (int)a["differentPoses"] > 1);
                }
                catch (Exception ex) { row["error"] = ex.ToString(); }
                finally { preview.Cleanup(); }
                // Write progress so a long GPU pass is inspectable after an MCP request timeout.
                File.WriteAllText(report + "/authoring-validation.json", rows.ToString());
            }
        }
    }
}
