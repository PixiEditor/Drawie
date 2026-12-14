using SkiaSharp;

namespace Drawie.Skia.Implementations;

public record SkiaVulkanTextureInfo
{
    public SKGraphiteVkTextureInfo VkTextureInfo { get; }
    public ulong ImageHandle { get; }
    public ulong Layout { get; }
    public uint QueueFamily { get; }

    public SkiaVulkanTextureInfo(SKGraphiteVkTextureInfo vkTextureInfo, ulong imageHandle, ulong layout, uint queueFamily)
    {
        VkTextureInfo = vkTextureInfo;
        ImageHandle = imageHandle;
        Layout = layout;
        QueueFamily = queueFamily;
    }
}