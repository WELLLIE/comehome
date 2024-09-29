using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PixelizeRenderFeature : ScriptableRendererFeature
{
    class PixelizeRenderPass : ScriptableRenderPass
    {
        private Material pixelizeMaterial;
        private RenderTargetIdentifier source;
        private RenderTargetHandle tempTexture;

        public float pixelSize;
        public float fadeScale;

        public PixelizeRenderPass(Material material)
        {
            this.pixelizeMaterial = material;
            tempTexture.Init("_TempPixelizeTexture");
        }

        public void Setup(RenderTargetIdentifier source)
        {
            this.source = source;
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (pixelizeMaterial == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("PixelizePass");

            pixelizeMaterial.SetFloat("_PixelSize", pixelSize);
            pixelizeMaterial.SetFloat("_FadeScale", fadeScale);

            RenderTextureDescriptor opaqueDesc = renderingData.cameraData.cameraTargetDescriptor;
            opaqueDesc.depthBufferBits = 0;

            cmd.GetTemporaryRT(tempTexture.id, opaqueDesc, FilterMode.Point);

            Blit(cmd, source, tempTexture.Identifier(), pixelizeMaterial, 0);
            Blit(cmd, tempTexture.Identifier(), source);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void FrameCleanup(CommandBuffer cmd)
        {
            if (cmd == null)
                return;

            cmd.ReleaseTemporaryRT(tempTexture.id);
        }
    }

    [Header("Pixelize Settings")]
    public Material pixelizeMaterial;

    [Range(0.0001f, 0.15f)]
    public float maxPixelSize = 0.1f;

    public float fadeScale = 1.0f;

    private PixelizeRenderPass pixelizePass;

    public override void Create()
    {
        pixelizePass = new PixelizeRenderPass(pixelizeMaterial)
        {
            renderPassEvent = RenderPassEvent.AfterRenderingTransparents
        };

        // 注册到 TransitionManager
        TransitionManager.Instance.RegisterPixelizeFeature(this);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (pixelizeMaterial == null)
        {
            Debug.LogWarning("Pixelize Material 未分配.");
            return;
        }

        pixelizePass.pixelSize = maxPixelSize;
        pixelizePass.fadeScale = fadeScale;
        pixelizePass.Setup(renderer.cameraColorTarget);
        renderer.EnqueuePass(pixelizePass);
    }
}
