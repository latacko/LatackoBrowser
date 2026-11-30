using System;
using SDL;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Vulkan;
using static SDL.SDL3;

namespace SdlManager;

public abstract unsafe class SdlWindow
{
    internal SDL_Window* window_ptr { get; private set; }
    public SurfaceKHR surface { get; private set; }
    KhrSurface khrSurface;
    public KhrSurface KhrSurface=>khrSurface;

    public void Create(Utf8String title, int width, int height, SDL_WindowFlags flags)
    {
        flags |= SDL_WindowFlags.SDL_WINDOW_VULKAN;
        window_ptr = SDL_CreateWindow("test", 800, 800, flags);
        SdlManager.RegisterWindow(this);
    }

    public void CreateSurface(Instance vulkanInstance)
    {
        if (!Vulkan.CreateVulkan.vk!.TryGetInstanceExtension(vulkanInstance, out khrSurface))
        {
            throw new NotSupportedException("KHR_surface extension not found.");
        }
        SurfaceKHR _surface;
        SDLBool sucess = SDL_Vulkan_CreateSurface(window_ptr, (VkInstance_T*)vulkanInstance.Handle, null, (VkSurfaceKHR_T**)&_surface);
        surface = _surface;
        if (!sucess)
        {
            throw new Exception("Failed to create surface");
        }
    }

    public virtual void Quit()
    {
    }
}
