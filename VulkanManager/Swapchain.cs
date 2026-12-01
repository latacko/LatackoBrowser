using System.Diagnostics;
using Silk.NET.Maths;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Units;
namespace Vulkan;

public unsafe class Swapchain : IDisposable
{
    public static Swapchain Instance;
    internal Vector2D<int> framebufferSize;

    internal KhrSwapchain? khrSwapChain;
    internal SwapchainKHR swapChain;
    internal Extent2D swapChainExtent;

    internal Image[] swapChainImages;
    internal static Format swapChainImageFormat;
    public bool recreatedSwapChain { get; internal set; }

    internal ImageView[] swapChainImageViews;
    // Framebuffer[] swapChainFrameBuffers;

    KhrSurface khrSurface;
    SurfaceKHR surface;


    public Swapchain(Vector2D<int> framebufferSize, KhrSurface khrSurface, SurfaceKHR surface)
    {
        Instance = this;
        this.framebufferSize = framebufferSize;

        this.khrSurface = khrSurface;
        this.surface = surface;
    }

    internal static SwapChainSupportDetails QuerySwapChainSupport(Silk.NET.Vulkan.PhysicalDevice physicalDevice)
    {
        SwapChainSupportDetails _details = new();

        Instance.khrSurface!.GetPhysicalDeviceSurfaceCapabilities(physicalDevice, Instance.surface, out _details.Capabilities);

        uint _formatCount = 0;
        Instance.khrSurface!.GetPhysicalDeviceSurfaceFormats(physicalDevice, Instance.surface, &_formatCount, null);

        if (_formatCount != 0)
        {
            _details.Formats = new SurfaceFormatKHR[_formatCount];
            fixed (SurfaceFormatKHR* formatsPtr = _details.Formats)
            {
                Instance.khrSurface.GetPhysicalDeviceSurfaceFormats(physicalDevice, Instance.surface, &_formatCount, formatsPtr);
            }
        }

        uint _presentModeCount = 0;
        Instance.khrSurface!.GetPhysicalDeviceSurfacePresentModes(physicalDevice, Instance.surface, &_presentModeCount, null);

        if (_presentModeCount != 0)
        {
            _details.PresentModes = new PresentModeKHR[_presentModeCount];
            fixed (PresentModeKHR* modesPtr = _details.PresentModes)
            {
                Instance.khrSurface.GetPhysicalDeviceSurfacePresentModes(physicalDevice, Instance.surface, &_presentModeCount, modesPtr);
            }
        }

        return _details;
    }

    SurfaceFormatKHR ChooseSwapSurfaceFormat(SurfaceFormatKHR[] availableFormats)
    {
        foreach (var availableFormat in availableFormats)
        {
            if (availableFormat.Format == Format.B8G8R8A8Srgb && availableFormat.ColorSpace == ColorSpaceKHR.SpaceSrgbNonlinearKhr)
            {
                return availableFormat;
            }
        }

        return availableFormats[0];
    }

    PresentModeKHR ChooseSwapPresentMode(PresentModeKHR[] availablePresentModes)
    {
        foreach (var presentMode in availablePresentModes)
        {
            if (presentMode == PresentModeKHR.MailboxKhr)
            {
                return presentMode;
            }
        }
        return PresentModeKHR.FifoKhr;
    }

    Extent2D ChooseSwapExtent(SurfaceCapabilitiesKHR capabilities)
    {
        if (capabilities.CurrentExtent.Width != uint.MaxValue)
        {
            return capabilities.CurrentExtent;
        }
        else
        {
            Extent2D actualExtent = new(
                width: (uint)framebufferSize.X,
                height: (uint)framebufferSize.Y
            );

            actualExtent.Width = Math.Clamp(actualExtent.Width, capabilities.MinImageExtent.Width, capabilities.MaxImageExtent.Width);
            actualExtent.Height = Math.Clamp(actualExtent.Height, capabilities.MinImageExtent.Height, capabilities.MaxImageExtent.Height);

            return actualExtent;
        }
    }

    internal void CreateSwapChain(SwapchainKHR oldSwapchain = default)
    {
        Console.WriteLine("CreateSwapChain: ");

        SwapChainSupportDetails _swapChainSupport = QuerySwapChainSupport(PhysicalDevice.physicalDevice);

        SurfaceFormatKHR _surfaceFormat = ChooseSwapSurfaceFormat(_swapChainSupport.Formats);
        PresentModeKHR _presentMode = ChooseSwapPresentMode(_swapChainSupport.PresentModes);
        Console.WriteLine($"Present mode: {_presentMode}");
        Extent2D _extent = ChooseSwapExtent(_swapChainSupport.Capabilities);

        uint _imageCount = _swapChainSupport.Capabilities.MinImageCount + 1;
        if (_swapChainSupport.Capabilities.MaxImageCount > 0 && _imageCount > _swapChainSupport.Capabilities.MaxImageCount)
            _imageCount = _swapChainSupport.Capabilities.MaxImageCount;

        SwapchainCreateInfoKHR _swapchainCreateInfoKHR = new(
            surface: surface,

            minImageCount: _imageCount,
            imageFormat: _surfaceFormat.Format,
            imageColorSpace: _surfaceFormat.ColorSpace,
            imageExtent: _extent,
            imageArrayLayers: 1,
            imageUsage: ImageUsageFlags.ColorAttachmentBit | ImageUsageFlags.TransferDstBit,

            preTransform: _swapChainSupport.Capabilities.CurrentTransform,
            compositeAlpha: CompositeAlphaFlagsKHR.OpaqueBitKhr,

            presentMode: _presentMode,
            clipped: Vk.True,

            oldSwapchain: oldSwapchain
        );

        QueueFamilyIndices indices = PhysicalDevice.Instance.FindQueueFamilies(PhysicalDevice.physicalDevice);
        uint[] _queueFamilyIndices = [indices.GraphicsFamily!.Value, indices.PresentFamily!.Value];

        fixed (uint* queueFamilyIndicesPtr = _queueFamilyIndices)
        {

            if (indices.GraphicsFamily != indices.PresentFamily)
            {
                _swapchainCreateInfoKHR.ImageSharingMode = SharingMode.Concurrent;
                _swapchainCreateInfoKHR.QueueFamilyIndexCount = 2;
                _swapchainCreateInfoKHR.PQueueFamilyIndices = queueFamilyIndicesPtr;
            }
            else
            {
                _swapchainCreateInfoKHR.ImageSharingMode = SharingMode.Exclusive;
                _swapchainCreateInfoKHR.QueueFamilyIndexCount = 0; // Optional
                _swapchainCreateInfoKHR.PQueueFamilyIndices = null; // Optional
            }

            if (!CreateVulkan.vk!.TryGetDeviceExtension(CreateVulkan.vulkanInstance, LogicalDevice.device, out khrSwapChain))
            {
                throw new NotSupportedException("VK_KHR_swapchain extension not found.");
            }

            var _result = khrSwapChain!.CreateSwapchain(LogicalDevice.device, &_swapchainCreateInfoKHR, null, out swapChain);

            if (_result != Result.Success)
            {
                throw new Exception("Failed to create swap chain! " + _result);
            }
        }
        khrSwapChain.GetSwapchainImages(LogicalDevice.device, swapChain, &_imageCount, null);
        swapChainImages = new Image[_imageCount];
        fixed (Image* imagesPtr = swapChainImages)
            khrSwapChain.GetSwapchainImages(LogicalDevice.device, swapChain, &_imageCount, imagesPtr);
        swapChainImageFormat = _surfaceFormat.Format;
        swapChainExtent = _extent;
        Console.WriteLine("New swapchain extend: " + _extent.Width + "x" + _extent.Height);
        Console.WriteLine($"Extent: {swapChainExtent.Width}x{swapChainExtent.Height}");
        Console.WriteLine($"Image count: {_imageCount}");
        UnitsConverter.Update(swapChainExtent.Width, swapChainExtent.Height);
    }

    internal void RecreateSwapChain(Func<Vector2D<int>> GetFrameBufferSize, Action? OnMinimized = null)
    {
        Stopwatch sw = new();
        sw.Start();
        this.framebufferSize = GetFrameBufferSize();
        Console.WriteLine("Frame buffer size: " + framebufferSize);

        // TODO Implement minimalized event in sdl manager
        // while (framebufferSize.X == 0 || framebufferSize.Y == 0)
        // {
        //     Console.WriteLine("Minimalized");
        //     framebufferSize = GetFrameBufferSize();
        //     OnMinimized?.Invoke();
        // }

        var oldSwapchain = swapChain;


        CleanUpSwapChain(false);
        Console.WriteLine($"CleanUpSwapChain: {sw.Elapsed.TotalMilliseconds:F3} ms");

        CreateSwapChain(oldSwapchain);
        Console.WriteLine($"CreateSwapChain: {sw.Elapsed.TotalMilliseconds:F3} ms");


        khrSwapChain?.DestroySwapchain(LogicalDevice.device, oldSwapchain, null);


        Console.WriteLine($"Destroy old swapchain: {sw.Elapsed.TotalMilliseconds:F3} ms");

        // CreateImageViews();
        Console.WriteLine($"CreateImageViews: {sw.Elapsed.TotalMilliseconds:F3} ms");

        Console.WriteLine($"TOTAL recreation: {sw.Elapsed.TotalMilliseconds:F3} ms");
    }

    internal void CreateImageViews()
    {
        Console.WriteLine("CreateImageViews: ");
        swapChainImageViews = new ImageView[swapChainImages.Length];

        for (int i = 0; i < swapChainImages.Length; i++)
        {
            swapChainImageViews[i] = ImageHelper.CreateImageView(swapChainImages[i], swapChainImageFormat);
            Console.WriteLine($"Created view: {swapChainImageViews[i].Handle}");
        }
    }
    void CleanUpSwapChain(bool destroySwapchain = true)
    {
        Console.WriteLine("CleanUpSwapChain: ");
        for (int i = 0; i < swapChainImageViews.Length; i++)
        {
            Console.WriteLine($"Destroying view: {swapChainImageViews[i].Handle}");
            LogicalDevice.DestroyImageView(swapChainImageViews[i], null);
        }
        swapChainImageViews = [];

        if (destroySwapchain)
            khrSwapChain?.DestroySwapchain(LogicalDevice.device, swapChain, null);
    }

    public void Dispose()
    {
        CleanUpSwapChain();
    }
}