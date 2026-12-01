using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
    // The normal world resolve writes encoded RGB here. UGUI blends directly on those
    // values; present decodes RGB only if the backbuffer will sRGB-encode it again.
    internal sealed class LittleGameOverlayPass : ScriptableRenderPass
    {
        private readonly Material blitMaterial;
        private readonly int pointPass;
        private RTHandle color;
        private RTHandle stencil;

        internal LittleGameOverlayPass(RenderPassEvent evt, Material material)
        {
            renderPassEvent = evt;
            useNativeRenderPass = false;
            profilingSampler = new ProfilingSampler("Little Game Gamma Overlay");
            blitMaterial = material;
            pointPass = material.FindPass("NearestDebugDraw");
        }

        internal RTHandle Setup(in CameraData camera)
        {
            var description = new RenderTextureDescriptor(camera.pixelWidth, camera.pixelHeight)
            {
                graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm,
                depthBufferBits = 0,
                msaaSamples = 1,
                useDynamicScale = false
            };
            RenderingUtils.ReAllocateIfNeeded(ref color, description, FilterMode.Point, name: "_LittleGameGammaColor");
            description.graphicsFormat = GraphicsFormat.None;
            description.depthStencilFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil);
            RenderingUtils.ReAllocateIfNeeded(ref stencil, description, FilterMode.Point, name: "_LittleGameGammaStencil");
            return color;
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData data)
        {
            var cmd = data.commandBuffer;
            ref var camera = ref data.cameraData;
            using (new ProfilingScope(cmd, profilingSampler))
            {
                CoreUtils.SetRenderTarget(cmd, color, stencil, ClearFlag.DepthStencil, Color.clear);
                cmd.SetViewport(camera.pixelRect);
                CoreUtils.SetKeyword(cmd, LittleGameOverlayOutput.GammaUIKeyword, true);
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                context.DrawUIOverlay(camera.camera);
                CoreUtils.SetKeyword(cmd, LittleGameOverlayOutput.GammaUIKeyword, false);

                CoreUtils.SetKeyword(cmd, ShaderKeywordStrings.LinearToSRGBConversion, false);
                CoreUtils.SetKeyword(cmd, LittleGameOverlayOutput.DecodeKeyword, !camera.requireSrgbConversion);
                RTHandleStaticHelpers.SetRTHandleStaticWrapper(RenderingUtils.GetCameraTargetIdentifier(ref data));
                var screen = RTHandleStaticHelpers.s_RTHandleWrapper;
                RenderingUtils.FinalBlit(cmd, ref camera, color, screen, RenderBufferLoadAction.DontCare,
                    RenderBufferStoreAction.Store, blitMaterial, pointPass);
                CoreUtils.SetKeyword(cmd, LittleGameOverlayOutput.DecodeKeyword, false);
                camera.renderer.ConfigureCameraTarget(screen, screen);
            }
        }

        internal void Dispose()
        {
            color?.Release();
            stencil?.Release();
        }
    }
}
