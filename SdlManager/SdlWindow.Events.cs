using System;

namespace SdlManager;

public abstract partial class SdlWindow
{
    public event Action OnMouseMove;

    internal void MouseMove()
    {
        OnMouseMove?.Invoke();
    }
}
