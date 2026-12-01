using System;
using Silk.NET.Maths;

namespace SdlManager;

public abstract partial class SdlWindow
{
    public event Action OnMouseMove;
    public event Action<Vector2D<int>> OnFramebufferResize;
    public Vector2D<int> FramebufferSize;

    public event Action<SDL.SDL_Keycode> OnKeyDown;
    internal void MouseMove()
    {
        OnMouseMove?.Invoke();
    }

    internal void FramebufferResize(Vector2D<int> newSize)
    {
        FramebufferSize = newSize;
        OnFramebufferResize?.Invoke(newSize);
    }

    internal void KeyDown(SDL.SDL_Keycode keycode)
    {
        OnKeyDown?.Invoke(keycode);
    }
}
