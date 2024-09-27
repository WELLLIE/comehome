using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PixelateRenderFeature : ScriptableRendererFeature
{
    class PixelateRenderPass : ScriptableRenderPass
    {
        public Material pixelateMaterial;

        private RenderTargetIdentifier source;
        private RenderTargetHandle temporaryTexture;

        public void Setup(RenderTargetIdentifier source)
        {
            this.source = source;
        }

        public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
        {
            temporaryTexture.Init("_TemporaryTexture");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (pixelateMaterial == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("PixelatePass");

            RenderTextureDescriptor opaqueDesc = renderingData.cameraData.cameraTargetDescriptor;
            opaqueDesc.depthBufferBits = 0;

            cmd.GetTemporaryRT(temporaryTexture.id, opaqueDesc, FilterMode.Point);

            // Blit to temporary texture with pixelate material
            Blit(cmd, source, temporaryTexture.Identifier(), pixelateMaterial);
            // Blit back to source
            Blit(cmd, temporaryTexture.Identifier(), source);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void FrameCleanup(CommandBuffer cmd)
        {
            if (cmd == null)
                throw new System.ArgumentNullException("cmd");

            cmd.ReleaseTemporaryRT(temporaryTexture.id);
        }
    }

    PixelateRenderPass pixelatePass;
    public Material pixelateMaterial;

    public override void Create()
    {
        pixelatePass = new PixelateRenderPass
        {
            renderPassEvent = RenderPassEvent.AfterRenderingTransparents,
            pixelateMaterial = pixelateMaterial
        };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        pixelatePass.Setup(renderer.cameraColorTarget);
        renderer.EnqueuePass(pixelatePass);
    }
}
