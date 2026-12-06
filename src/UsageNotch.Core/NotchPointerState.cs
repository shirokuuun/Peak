namespace UsageNotch.Core;

// A dismissal lasts until the pointer has stayed outside the covered area continuously.
public sealed class NotchPointerState
{
    public static readonly TimeSpan RestoreDelay = TimeSpan.FromSeconds(2.5);
    private DateTimeOffset? _awaySince;
    public bool IsSteppedAside { get; private set; }

    public void StepAside()
    {
        IsSteppedAside = true;
        _awaySince = null;
    }

    public void Update(bool pointerNear, DateTimeOffset now)
    {
        if (!IsSteppedAside) return;
        if (pointerNear) { _awaySince = null; return; }
        _awaySince ??= now;
        if (now - _awaySince.Value >= RestoreDelay) Reset();
    }

    public void Reset()
    {
        IsSteppedAside = false;
        _awaySince = null;
    }
}
