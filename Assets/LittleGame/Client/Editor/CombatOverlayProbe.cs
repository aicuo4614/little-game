using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace LittleGame.Client.Editor
{
    /// <summary>Editor-only measurements of the final game framebuffer.</summary>
    [InitializeOnLoad]
    internal static class CombatOverlayProbe
    {
        private static UniversalRenderPipelineAsset pipeline;
        private static float originalScale;
        private static GameObject probe;
        private static Camera world;
        private static int worldMask;
        private static Color worldBackground;
        private static bool worldPost;
        private static Color frameBackground;

        static CombatOverlayProbe()
        {
            EditorApplication.playModeStateChanged += change =>
            {
                if (change == PlayModeStateChange.ExitingPlayMode) Restore();
            };
            AssemblyReloadEvents.beforeAssemblyReload += Restore;
            RenderPipelineManager.beginCameraRendering += BeforeCamera;
            RenderPipelineManager.endCameraRendering += AfterCamera;
        }

        internal static float SetScale(float scale)
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline != asset)
            {
                RestoreScale();
                pipeline = asset;
                if (pipeline != null) originalScale = pipeline.renderScale;
            }
            if (pipeline == null) throw new System.InvalidOperationException("没有活动 URP 资源");
            pipeline.renderScale = scale;
            return pipeline.renderScale;
        }

        internal static void SetSwatches(Camera camera, bool enabled)
        {
            RestoreWorld();
            if (!enabled) return;
            world = camera;
            worldMask = camera.cullingMask;
            worldBackground = camera.backgroundColor;
            var urp = camera.GetUniversalAdditionalCameraData();
            worldPost = urp.renderPostProcessing;
            camera.cullingMask = 0;
            camera.backgroundColor = Color.black;
            urp.renderPostProcessing = false;

            probe = new GameObject("OverlayBlendProbe", typeof(RectTransform));
            AOTUiRoot.Instance.Mount((RectTransform)probe.transform, UiSortingLayer.Debug);
            // Compare white over the black camera output and white over opaque black UGUI.
            Swatch(.18f, .56f, new Color(1, 1, 1, .5f));
            Swatch(.50f, .56f, Color.black);
            Swatch(.50f, .56f, new Color(1, 1, 1, .5f));
            Swatch(.82f, .56f, Color.white);
        }

        private static void BeforeCamera(ScriptableRenderContext context, Camera camera)
        {
            if (!world || world != camera) return;
            frameBackground = camera.backgroundColor;
            camera.backgroundColor = Color.black;
        }

        private static void AfterCamera(ScriptableRenderContext context, Camera camera)
        {
            if (!world || world != camera) return;
            camera.backgroundColor = frameBackground;
        }

        private static void Swatch(float x, float y, Color color)
        {
            var go = new GameObject("Swatch", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(probe.transform, false);
            rect.anchorMin = new Vector2(x - .085f, y - .045f);
            rect.anchorMax = new Vector2(x + .085f, y + .045f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>();
            AOTUiRoot.Instance.UseOverlayMaterial(image);
            image.color = color;
            image.raycastTarget = false;
        }

        private static void RestoreWorld()
        {
            if (probe != null)
            {
                probe.SetActive(false);
                Object.DestroyImmediate(probe);
            }
            probe = null;
            if (world != null)
            {
                world.cullingMask = worldMask;
                world.backgroundColor = worldBackground;
                world.GetUniversalAdditionalCameraData().renderPostProcessing = worldPost;
            }
            world = null;
        }

        private static void RestoreScale()
        {
            if (pipeline != null) pipeline.renderScale = originalScale;
            pipeline = null;
        }

        private static void Restore()
        {
            RestoreWorld();
            RestoreScale();
            LittleGameOverlayOutput.Enabled = true;
        }
    }
}
