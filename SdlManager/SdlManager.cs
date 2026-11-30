using System;
using SDL;
using static SDL.SDL3;
namespace SdlManager;

public static class SdlManager
{
    static readonly Dictionary<SDL_WindowID, SdlWindow> windows = [];
    static bool run = true;
    public static unsafe void RegisterWindow(SdlWindow window)
    {
        windows.Add(SDL_GetWindowID(window.window_ptr), window);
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
        windows[windowId].Quit();
        SDL_DestroyWindow(windows[windowId].window_ptr);
    }

    public static void Init()
    {
        SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO);
    }

    public static unsafe void Run()
    {
        SDL_Event e;

        while (run)
        {
            while (SDL_PollEvent(&e))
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

        SDL_Quit();
    }
}
