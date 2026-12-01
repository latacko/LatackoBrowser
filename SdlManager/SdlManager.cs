using System;
using System.Diagnostics;
using SDL;
using static SDL.SDL3;
namespace SdlManager;

public static class SdlManager
{
    static readonly List<SdlWindow> windowList = [];
    static readonly Dictionary<SDL_WindowID, SdlWindow> windows = [];
    static bool run = true;
    public static unsafe void RegisterWindow(SdlWindow window)
    {
        windows.Add(SDL_GetWindowID(window.window_ptr), window);
        windowList.Add(window);
    }

    public static unsafe byte** GetInstanceExtensions(out uint count)
    {
        uint c = 0;
        byte** extensions = SDL_Vulkan_GetInstanceExtensions(&c);
        count = c;
        return extensions;
    }

    public static void Quit()
    {
        run = false;
    }

    public static unsafe void DestroyWindow(SDL_WindowID windowId)
    {
        windowList.Remove(windows[windowId]);
        windows[windowId].Quit();
        windows.Remove(windowId);
    }

    public static void Init()
    {
        SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO);
    }

    public static unsafe void Run()
    {
        SDL_Event e;
        ulong freq = SDL_GetPerformanceFrequency();
        ulong last = SDL_GetPerformanceCounter();
        while (run)
        {
            ulong now = SDL_GetPerformanceCounter();
            double deltaTime = (now - last) / (double)freq; // ms
            last = now;

            while (SDL_PollEvent(&e))
            {
                HandleEvent(e);
            }
            for (int i = 0; i < windowList.Count; i++)
            {
                var w = windowList[i];

                if (!w.IsRunning) continue;

                w.Update(deltaTime);
                w.Render(deltaTime);
            }
        }

        SDL_Quit();
    }

    public static void HandleEvent(SDL_Event e)
    {
        switch (e.Type)
        {
            case SDL_EventType.SDL_EVENT_QUIT:
                run = false;
                break;

            case SDL_EventType.SDL_EVENT_WINDOW_CLOSE_REQUESTED:
                DestroyWindow(e.window.windowID);
                if (windows.Count == 0)
                    run = false;
                break;
        }
    }
}
