using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
    /// <summary>Opt-in SDR gamma composition for the battle's native-resolution UGUI overlay.</summary>
    public static class LittleGameOverlayOutput
    {
        private static Camera screenCamera;
        public static bool Enabled { get; set; } = true;
        public static bool CompositesInGamma { get; internal set; }
        internal static bool OwnsCurrentRenderCall { get; set; }
        public static Vector2Int WorldTargetSize { get; internal set; }
        internal const string GammaUIKeyword = "_LITTLE_GAME_GAMMA_UI";
        internal const string DecodeKeyword = "_LITTLE_GAME_GAMMA_TO_LINEAR";

        public static void Register(Camera camera)
        {
            screenCamera = camera;
        }

        public static void Unregister(Camera camera)
        {
            if (screenCamera != camera) return;
            screenCamera = null;
            CompositesInGamma = false;
            WorldTargetSize = default;
        }

        internal static bool OwnsOverlay(IList<Camera> cameras)
        {
            return Enabled && screenCamera && cameras.Contains(screenCamera)
                && screenCamera.isActiveAndEnabled && screenCamera.cameraType == CameraType.Game
                && screenCamera.targetTexture == null && screenCamera.targetDisplay == 0
                && screenCamera.rect == new Rect(0, 0, 1, 1) && !screenCamera.stereoEnabled
                && QualitySettings.activeColorSpace == ColorSpace.Linear
                && SystemInfo.IsFormatSupported(GraphicsFormat.R8G8B8A8_UNorm, FormatUsage.Render);
        }

        internal static bool IsRegistered(Camera camera) => screenCamera == camera;

        internal static bool UsesGamma(in CameraData data)
        {
            // The caller also checks the normal URP overlay ownership and final-target flags.
            return OwnsCurrentRenderCall && IsRegistered(data.camera) && !data.isHDROutputActive;
        }
    }
}
