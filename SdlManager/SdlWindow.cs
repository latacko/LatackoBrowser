using System;
using System.Text;
using SDL;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Vulkan;
using static SDL.SDL3;

namespace SdlManager;

public abstract unsafe partial class SdlWindow : IDisposable
{
    internal SDL_Window* window_ptr { get; private set; }
    public SurfaceKHR surface { get; private set; }
    KhrSurface khrSurface;
    public KhrSurface KhrSurface => khrSurface;
    Instance vulkanInstance;
    public bool IsRunning {get; private set;} = false;

    string _title = "";
    public string Title
    {
        get => _title;
        set
        {
            SetTitle(value);
        }
    }

    public void Create(Utf8String title, int width, int height, SDL_WindowFlags flags = SDL_WindowFlags.SDL_WINDOW_VULKAN)
    {
        flags |= SDL_WindowFlags.SDL_WINDOW_VULKAN;
        window_ptr = SDL_CreateWindow("test", width, height, flags);

        SdlManager.RegisterWindow(this);

        int _created_width=0;
        int _created_height=0;
        SDL_GetWindowSizeInPixels(window_ptr, &_created_width, &_created_height);
        FramebufferSize = new(_created_width, _created_height);
    }

    public void CreateSurface(Instance vulkanInstance)
    {
        this.vulkanInstance = vulkanInstance;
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

    public virtual void Start()
    {
        IsRunning = true;
    }

    protected abstract void OnUpdate(double deltaTime);
    protected abstract void OnRender(double deltaTime);

    internal void Update(double deltaTime)
    {
        OnUpdate(deltaTime);
    }
    internal void Render(double deltaTime)
    {
        OnRender(deltaTime);
    }

    public void SetTitle(string title)
    {
        _title = title;
        SDL_SetWindowTitle(window_ptr, Encoding.UTF8.GetBytes(title));
    }

    public void SetSize(int width, int height)
    {
        SDL_SetWindowSize(window_ptr, width, height);
    }

    public virtual void Quit()
    {
    }

    public void Dispose()
    {
        SdlManager.DestroyWindow(SDL_GetWindowID(window_ptr));
        SurfaceKHR _surface = surface;
        SDL_Vulkan_DestroySurface((VkInstance_T*)vulkanInstance.Handle, (VkSurfaceKHR_T*)&_surface, null);
        SDL_DestroyWindow(window_ptr);
    }
}
