using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.UI;

public class SkeetVisionRenderFeature : ScriptableRendererFeature
{
    [SerializeField] SkeetVisionRenderFeatureSettings settings;
    SkeetVisionRenderFeaturePass m_ScriptablePass;

    /// <inheritdoc/>
    public override void Create()
    {
        m_ScriptablePass = new SkeetVisionRenderFeaturePass(settings);

        // Configures where the render pass should be injected.
        m_ScriptablePass.renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;

        // You can request URP color texture and depth buffer as inputs by uncommenting the line below,
        // URP will ensure copies of these resources are available for sampling before executing the render pass.
        // Only uncomment it if necessary, it will have a performance impact, especially on mobiles and other TBDR GPUs where it will break render passes.
        m_ScriptablePass.ConfigureInput(ScriptableRenderPassInput.Color | ScriptableRenderPassInput.Depth);

        // You can request URP to render to an intermediate texture by uncommenting the line below.
        // Use this option for passes that do not support rendering directly to the backbuffer.
        // Only uncomment it if necessary, it will have a performance impact, especially on mobiles and other TBDR GPUs where it will break render passes.
        m_ScriptablePass.requiresIntermediateTexture = true;
    }

    // Here you can inject one or multiple render passes in the renderer.
    // This method is called when setting up the renderer once per-camera.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_ScriptablePass);
    }

    // Use this class to pass around settings from the feature to the pass
    [Serializable]
    public class SkeetVisionRenderFeatureSettings
    {
        public LayerMask highlightLayer;
        public Material maskMaterial;
        public Material skeetVisionCompositeMaterial;
    }

    class SkeetVisionRenderFeaturePass : ScriptableRenderPass
    {
        readonly SkeetVisionRenderFeatureSettings settings;

        public SkeetVisionRenderFeaturePass(SkeetVisionRenderFeatureSettings settings)
        {
            this.settings = settings;
        }

        // This class stores the data needed by the RenderGraph pass.
        // It is passed as a parameter to the delegate function that executes the RenderGraph pass.
        private class MaskPassData
        {
            public RendererListHandle objectsToDraw;
        }

        private class CompositePassData
        {
            public Material compositeMaterial;
            public TextureHandle cameraColor;
            public TextureHandle maskHandle;
        }

        // This static method is passed as the RenderFunc delegate to the RenderGraph render pass.
        // It is used to execute draw commands.
        static void ExecutePass(MaskPassData data, RasterGraphContext context)
        {
            context.cmd.DrawRendererList(data.objectsToDraw);
        }

        // Pass to apply the comp texture to the whole screen
        static void ExecuteCompositePass(CompositePassData data, RasterGraphContext context)
        {
            Blitter.BlitTexture(
                context.cmd,
                data.cameraColor,
                new Vector4(1, 1, 0, 0),
                data.compositeMaterial,
                0
            );
        }

        // RecordRenderGraph is where the RenderGraph handle can be accessed, through which render passes can be added to the graph.
        // FrameData is a context container through which URP resources can be accessed and managed.
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            const string passName = "Render Custom Pass";

            // Use this scope to set the required inputs and outputs of the pass and to
            // setup the passData with the required properties needed at pass execution time.

            // Make use of frameData to access resources and camera data through the dedicated containers.
            // Eg:
            // UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

            // Tell unity we need to take a texture
            TextureDesc maskDesc = resourceData.activeColorTexture.GetDescriptor(renderGraph);
            
            maskDesc.name = "Skeet Vision Mask";

            maskDesc.clearBuffer = true;
            maskDesc.clearColor = Color.black;

            TextureHandle skeetMaskHandle = renderGraph.CreateTexture(maskDesc);

            
            // This adds a raster render pass to the graph, specifying the name and the data type that will be passed to the ExecutePass function.
            using (var builder = renderGraph.AddRasterRenderPass<MaskPassData>(passName, out var passData))
            {
                
                // Setup pass inputs and outputs through the builder interface.
                // Eg:
                // builder.UseTexture(sourceTexture);
                // TextureDesc colorDescriptor = resourceData.activeColorTexture.GetDescriptor(renderGraph);
                // colorDescriptor.name = "Destination Texture";
                // TextureHandle destination = renderGraph.CreateTexture(colorDescriptor);
                // This sets the render target of the pass to the active color texture. Change it to your own render target as needed.

                // TH - Tells render graph what texture the pass will START with and WRITE to
                builder.SetRenderAttachment(skeetMaskHandle, 0, AccessFlags.Write);

                // TH - make the tex available after the pass
                //      can now find it using: _SkeetVisionMask
                builder.SetGlobalTextureAfterPass(
                    skeetMaskHandle,
                    Shader.PropertyToID("_SkeetVisionMask")
                );

                // Get information about the current camera and what it can see.
                UniversalRenderingData renderingData =
                    frameData.Get<UniversalRenderingData>();

                UniversalCameraData cameraData =
                    frameData.Get<UniversalCameraData>();

                UniversalLightData lightData =
                    frameData.Get<UniversalLightData>();

                // Only consider opaque objects on our selected layer.
                FilteringSettings filterSettings = new FilteringSettings(
                    RenderQueueRange.all,
                    settings.highlightLayer
                );

                // Look for standard URP shader passes.
                var shaderTags = new System.Collections.Generic.List<ShaderTagId>
                {
                    new ShaderTagId("UniversalForward"),
                    new ShaderTagId("UniversalForwardOnly"),
                    new ShaderTagId("SRPDefaultUnlit"),
                    new ShaderTagId("Universal2D"),
                };

                // Describe how Unity should draw the selected objects.
                DrawingSettings drawSettings = RenderingUtils.CreateDrawingSettings(
                    shaderTags,
                    renderingData,
                    cameraData,
                    lightData,
                    cameraData.defaultOpaqueSortFlags
                );

                drawSettings.overrideMaterial = settings.maskMaterial;
                // Combine the camera's visible objects with our drawing and filtering rules.
                RendererListParams listParams = new RendererListParams(
                    renderingData.cullResults,
                    drawSettings,
                    filterSettings
                );

                // Create the list and store its handle in PassData.
                passData.objectsToDraw = renderGraph.CreateRendererList(listParams);

                // Tell Render Graph that this pass needs the list.
                builder.UseRendererList(passData.objectsToDraw);

                // Assigns the ExecutePass function to the render pass delegate. This will be called by the render graph when executing the pass.
                builder.SetRenderFunc((MaskPassData data, RasterGraphContext context) => ExecutePass(data, context));
            }

            // Cannot read and write to the same texture (activeColorTexture)
            TextureDesc outputDesc = resourceData.activeColorTexture.GetDescriptor(renderGraph);

            outputDesc.name = "Skeet Vision Output";
            outputDesc.clearBuffer = false; // Don't clear bc we are overwriting every pixel

            TextureHandle outputHandle = renderGraph.CreateTexture(outputDesc);

            // Composite pass
            using (var builder = renderGraph.AddRasterRenderPass<CompositePassData>(passName, out var passData))
            {
                passData.compositeMaterial = settings.skeetVisionCompositeMaterial;
                passData.maskHandle = skeetMaskHandle;
               
                passData.cameraColor = resourceData.activeColorTexture;

                builder.UseTexture(passData.maskHandle, AccessFlags.Read);
                builder.UseTexture(passData.cameraColor, AccessFlags.Read);
                builder.UseTexture(resourceData.cameraDepthTexture, AccessFlags.Read);

                builder.UseGlobalTexture(
                    Shader.PropertyToID("_SkeetVisionMask"),
                    AccessFlags.Read
                );

                builder.SetRenderAttachment(
                    outputHandle,
                    0,
                    AccessFlags.Write
                );
                
                builder.SetRenderFunc((CompositePassData data, RasterGraphContext context) => ExecuteCompositePass(data, context));
            }

            // Tell URP to continue with the correct modified output
            resourceData.cameraColor = outputHandle;
        }
    }
}
