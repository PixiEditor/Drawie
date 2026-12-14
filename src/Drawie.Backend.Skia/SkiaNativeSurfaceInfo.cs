using Drawie.Backend.Core.Surfaces;
using Drawie.Skia.Implementations;
using SkiaSharp;

namespace Drawie.Skia;

public class SkiaNativeSurfaceInfo : INativeSurfaceInfo
{
    public SkiaVulkanTextureInfo VkImageInfo { get; }
    public GRGlFramebufferInfo? GlFramebufferInfo { get; }
    public GRGlTextureInfo? GlTextureInfo { get; }

    private GRBackendTexture texture;
    private GRBackendRenderTarget target;

    public SkiaNativeSurfaceInfo(SkiaVulkanTextureInfo vulkanTextureInfo)
    {
        VkImageInfo = vulkanTextureInfo;
    }

    public SkiaNativeSurfaceInfo(GRBackendRenderTarget backendRenderTarget, GRGlFramebufferInfo grGlFramebufferInfo)
    {
        this.target = backendRenderTarget;
        GlFramebufferInfo = grGlFramebufferInfo;
    }

    public SkiaNativeSurfaceInfo(GRBackendTexture backendRenderTarget, GRGlTextureInfo grGlFramebufferInfo)
    {
        GlTextureInfo = grGlFramebufferInfo;
        texture = backendRenderTarget;
    }


    public ulong SurfaceId => VkImageInfo?.ImageHandle ?? target?.GetGlFramebufferInfo().FramebufferObjectId ?? GlTextureInfo.Value.Id;
}