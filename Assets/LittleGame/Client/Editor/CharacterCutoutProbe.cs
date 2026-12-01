using System;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace LittleGame.Client.Editor
{
    // Pixel evidence for alpha clipping in every character rendering pass.
    internal static class CharacterCutoutProbe
    {
        [MenuItem("Little Game/Characters/Validate Character Cutout")]
        public static void Run()
        {
            const string report = "Reports/Design/20261201-unit-roster/unity";
            Directory.CreateDirectory(report);
            var texture = new Texture2D(2, 1, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point };
            texture.SetPixels(new[] { new Color(1, 1, 1, .25f), new Color(1, 1, 1, .75f) }); texture.Apply();
            var mesh = new Mesh { name = "CutoutProbeQuad" };
            mesh.vertices = new[] { new Vector3(-.9f, -.9f, 0), new Vector3(.9f, -.9f, 0), new Vector3(.9f, .9f, 0), new Vector3(-.9f, .9f, 0) };
            mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 }; mesh.RecalculateNormals();
            var cutout = new Material(Shader.Find("Roco/CharacterCutout"));
            var opaque = new Material(Shader.Find("Roco/Character"));
            var background = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            background.SetColor("_BaseColor", Color.green); background.SetFloat("_Cull", 0);
            var rows = new JArray();
            bool asyncCompilation = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            try
            {
                foreach (var material in new[] { cutout, opaque })
                {
                    material.SetTexture("_BaseMap", texture); material.SetColor("_BaseColor", Color.white);
                    material.SetFloat("_DyeStrength", 0); material.SetFloat("_AOStrength", 0);
                    material.SetFloat("_SpecialIntensity", 0); material.SetFloat("_Cull", 0);
                }
                foreach (string pass in new[] { "Forward", "ShadowCaster", "DepthOnly", "DepthNormals" })
                {
                    foreach (float threshold in new[] { 0f, .5f, 1f })
                    {
                        cutout.SetFloat("_Cutoff", threshold);
                        rows.Add(Draw(mesh, cutout, background, pass, threshold >= .5f, threshold >= 1f,
                            report + "/cutout-" + pass + "-" + threshold.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ".png"));
                    }
                    cutout.SetFloat("_Cutoff", .5f); cutout.SetColor("_BaseColor", new Color(1, 1, 1, .5f));
                    rows.Add(Draw(mesh, cutout, background, pass, true, true, null));
                    cutout.SetColor("_BaseColor", Color.white);
                }
                rows.Add(Draw(mesh, opaque, background, "Forward", false, false, null));
                bool passed = true;
                foreach (JObject row in rows) passed &= (bool)row["passed"];
                File.WriteAllText(report + "/cutout-probe.json", new JObject {
                    ["scope"] = "Editor GPU direct-pass pixel checks; no phone GPU validation",
                    ["device"] = SystemInfo.graphicsDeviceName, ["api"] = SystemInfo.graphicsDeviceType.ToString(),
                    ["passed"] = passed, ["checks"] = rows,
                }.ToString());
                if (!passed) throw new InvalidOperationException("Cutout pixel checks failed; see cutout-probe.json");
                Debug.Log("Character Cutout pixel checks passed: " + rows.Count);
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation = asyncCompilation;
                UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(mesh);
                UnityEngine.Object.DestroyImmediate(cutout); UnityEngine.Object.DestroyImmediate(opaque);
                UnityEngine.Object.DestroyImmediate(background);
            }
        }

        private static JObject Draw(Mesh mesh, Material front, Material background, string pass, bool leftHole, bool rightHole, string imagePath)
        {
            int passIndex = front.FindPass(pass);
            if (passIndex < 0) throw new InvalidOperationException("Missing pass " + pass);
            var rt = RenderTexture.GetTemporary(256, 128, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            var image = new Texture2D(256, 128, TextureFormat.RGBA32, false, true);
            var previous = RenderTexture.active;
            var cmd = new CommandBuffer { name = "Character Cutout Pixel Probe" };
            try
            {
                var camera = Matrix4x4.TRS(new Vector3(0, 0, -2), Quaternion.identity, Vector3.one);
                var view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * camera.inverse;
                var projection = Matrix4x4.Ortho(-1, 1, -1, 1, .1f, 10);
                cmd.SetRenderTarget(rt); cmd.ClearRenderTarget(true, true, Color.black);
                cmd.SetViewProjectionMatrices(view, projection);
                cmd.SetGlobalVector("_LightDirection", new Vector4(0, 0, -1, 0));
                cmd.SetGlobalVector("_ShadowBias", Vector4.zero);
                cmd.DrawMesh(mesh, Matrix4x4.identity, front, 0, passIndex);
                cmd.DrawMesh(mesh, Matrix4x4.Translate(new Vector3(0, 0, .5f)), background, 0, 0);
                Graphics.ExecuteCommandBuffer(cmd);
                RenderTexture.active = rt; image.ReadPixels(new Rect(0, 0, 256, 128), 0, 0); image.Apply();
                var left = image.GetPixel(64, 64); var right = image.GetPixel(192, 64);
                bool leftIsHole = left.g > .8f && left.r < .1f && left.b < .1f;
                bool rightIsHole = right.g > .8f && right.r < .1f && right.b < .1f;
                if (imagePath != null) File.WriteAllBytes(imagePath, image.EncodeToPNG());
                return new JObject {
                    ["shader"] = front.shader.name, ["pass"] = pass,
                    ["cutoff"] = front.HasProperty("_Cutoff") ? front.GetFloat("_Cutoff") : -1,
                    ["tintAlpha"] = front.GetColor("_BaseColor").a,
                    ["left"] = left.ToString(), ["right"] = right.ToString(),
                    ["leftHole"] = leftIsHole, ["rightHole"] = rightIsHole,
                    ["expectedLeftHole"] = leftHole, ["expectedRightHole"] = rightHole,
                    ["passed"] = leftHole == leftIsHole && rightHole == rightIsHole,
                };
            }
            finally
            {
                cmd.Release(); RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt);
                UnityEngine.Object.DestroyImmediate(image);
            }
        }
    }
}
