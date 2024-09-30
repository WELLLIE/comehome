using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CRTRenderFeature : ScriptableRendererFeature
{
    class CRTRenderPass : ScriptableRenderPass
    {
        private Material crtMaterial;
        private RenderTargetIdentifier source;
        private RenderTargetHandle temporaryColorTexture;

        public CRTRenderPass(Material material)
        {
            this.crtMaterial = material;
            temporaryColorTexture.Init("_TemporaryColorTexture");
        }

        public void Setup(RenderTargetIdentifier source)
        {
            this.source = source;
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (crtMaterial == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("CRT Post-Process");

            RenderTextureDescriptor opaqueDesc = renderingData.cameraData.cameraTargetDescriptor;
            opaqueDesc.depthBufferBits = 0;

            cmd.GetTemporaryRT(temporaryColorTexture.id, opaqueDesc, FilterMode.Bilinear);

            // Blit 原始图像到临时纹理
            Blit(cmd, source, temporaryColorTexture.Identifier());

            // 使用 CRT Shader 进行后处理
            Blit(cmd, temporaryColorTexture.Identifier(), source, crtMaterial, 0);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void FrameCleanup(CommandBuffer cmd)
        {
            if (cmd == null)
                return;

            cmd.ReleaseTemporaryRT(temporaryColorTexture.id);
        }
    }

    [Header("CRT Settings")]
    public Material crtMaterial;

    CRTRenderPass crtRenderPass;

    public override void Create()
    {
        if (crtMaterial == null)
        {
            Debug.LogError("CRT Material 未分配.");
            return;
        }

        crtRenderPass = new CRTRenderPass(crtMaterial)
        {
            renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing
        };

        // 注册到 TransitionManager
        TransitionManager.Instance.RegisterCRTRenderFeature(this);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (crtMaterial == null)
        {
            Debug.LogWarning("CRT Material 未分配.");
            return;
        }

        crtRenderPass.Setup(renderer.cameraColorTarget);
        renderer.EnqueuePass(crtRenderPass);
    }
}
