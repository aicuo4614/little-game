using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace LittleGame.Client.Editor
{
    /// <summary>隔离采样角色和绑点，返回可用于标注的图像坐标。</summary>
    internal static class CharacterBindingCapture
    {
        internal static object Capture(UnitMono source, string clipName, float time, float yaw, string label)
        {
            if (float.IsNaN(time) || float.IsInfinity(time) || time < 0 || float.IsNaN(yaw) || float.IsInfinity(yaw))
                throw new ArgumentException("采样时间和角度必须为有限数。");
            var preview = new PreviewRenderUtility();
            Texture2D image = null;
            try
            {
                var instance = UnityEngine.Object.Instantiate(source.gameObject);
                preview.AddSingleGO(instance);
                instance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var unit = instance.GetComponent<UnitMono>();
                var animator = instance.GetComponentInChildren<Animator>();
                if (!string.IsNullOrEmpty(clipName))
                {
                    var clips = animator && animator.runtimeAnimatorController ? animator.runtimeAnimatorController.animationClips : null;
                    var clip = clips?.FirstOrDefault(x => x.name == clipName);
                    if (!clip) throw new ArgumentException("找不到动画 " + clipName);
                    if (time > clip.length) throw new ArgumentException("采样时间超过动画长度。");
                    clip.SampleAnimation(instance, time);
                }
                foreach (var skin in instance.GetComponentsInChildren<SkinnedMeshRenderer>()) skin.updateWhenOffscreen = true;
                var renderers = instance.GetComponentsInChildren<Renderer>().Where(x => x.enabled && x.gameObject.activeInHierarchy).ToArray();
                if (renderers.Length == 0) throw new InvalidOperationException("角色没有可见模型。");
                var bounds = VisibleBounds(renderers[0]);
                foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(VisibleBounds(renderer));
                foreach (var row in unit.UnitNodeDatas.Where(x => x.UnitNodeTrans)) bounds.Encapsulate(row.UnitNodeTrans.position);
                var camera = preview.camera;
                camera.orthographic = true;
                camera.orthographicSize = Mathf.Max(bounds.size.y * .70f, new Vector2(bounds.size.x, bounds.size.z).magnitude * .9f);
                camera.nearClipPlane = .01f;
                camera.farClipPlane = 100f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.12f, .14f, .18f, 1);
                camera.transform.position = bounds.center + Quaternion.Euler(0, yaw, 0) * new Vector3(0, .10f, 1).normalized * Mathf.Max(3, bounds.size.magnitude * 2);
                camera.transform.LookAt(bounds.center);
                preview.lights[0].intensity = 1.25f;
                preview.lights[0].transform.rotation = Quaternion.Euler(35, -35, 0);
                preview.lights[1].intensity = .8f;
                preview.lights[1].transform.rotation = Quaternion.Euler(315, 145, 0);
                preview.ambientColor = new Color(.55f, .55f, .60f);
                const int width = 720, height = 900;
                preview.BeginPreview(new Rect(0, 0, width, height), GUIStyle.none);
                preview.Render(true);
                var rendered = preview.EndPreview();
                var previous = RenderTexture.active;
                var target = RenderTexture.GetTemporary(width, height, 0);
                try
                {
                    Graphics.Blit(rendered, target);
                    RenderTexture.active = target;
                    image = new Texture2D(width, height, TextureFormat.RGBA32, false);
                    image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                    image.Apply();
                }
                finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target); }
                string suffix = string.IsNullOrEmpty(label) ? DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") : label;
                if (suffix.Length > 100 || suffix.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_'))
                    throw new ArgumentException("label 只支持字母、数字、横线、下划线，最多100字符。");
                string directory = "Reports/Art/CharacterBindings/20261130";
                Directory.CreateDirectory(directory);
                string path = System.IO.Path.GetFullPath(directory + "/" + suffix + ".png");
                File.WriteAllBytes(path, image.EncodeToPNG());
                var result = new
                {
                    imagePath = path, width, height, clip = clipName, time, yaw,
                    nodes = unit.UnitNodeDatas.Select(row =>
                    {
                        var point = row.UnitNodeTrans;
                        Vector3 projected = point ? camera.WorldToViewportPoint(point.position) : Vector3.zero;
                        return new { nodeType = row.UnitNodeType.ToString(), node = CharacterEditorMcp.Point(point, unit.transform),
                            pixel = new[] { projected.x * width, (1 - projected.y) * height }, visible = point && projected.z > 0 && projected.x >= 0 && projected.x <= 1 && projected.y >= 0 && projected.y <= 1 };
                    }).ToArray()
                };
                File.WriteAllText(System.IO.Path.ChangeExtension(path, ".json"), Newtonsoft.Json.JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented));
                return result;
            }
            finally { if (image) UnityEngine.Object.DestroyImmediate(image); preview.Cleanup(); }
        }

        // 导入器的蒙皮包围盒可能覆盖所有动作，取当前姿势的实际网格避免角色在证据图中过小。
        private static Bounds VisibleBounds(Renderer renderer)
        {
            if (!(renderer is SkinnedMeshRenderer skin)) return renderer.bounds;
            var mesh = new Mesh();
            try
            {
                skin.BakeMesh(mesh);
                var vertices = mesh.vertices;
                if (vertices.Length == 0) return renderer.bounds;
                var bounds = new Bounds(skin.transform.TransformPoint(vertices[0]), Vector3.zero);
                foreach (var vertex in vertices) bounds.Encapsulate(skin.transform.TransformPoint(vertex));
                return bounds;
            }
            finally { UnityEngine.Object.DestroyImmediate(mesh); }
        }
    }
}
