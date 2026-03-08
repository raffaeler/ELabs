using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace WpfUI;

public sealed class UIAwaiter : ICriticalNotifyCompletion
{
    private static readonly SendOrPostCallback _invokeContinuation =
        static state => ((Action)state!).Invoke();

    private readonly SynchronizationContext _uiContext;

    public UIAwaiter(SynchronizationContext? uiContext = null)
    {
        _uiContext = uiContext
            ?? SynchronizationContext.Current
            ?? throw new InvalidOperationException("No SynchronizationContext is available.");
    }

    public UIAwaiter GetAwaiter() => this;

    public bool IsCompleted => _uiContext == SynchronizationContext.Current;

    public void OnCompleted(Action continuation)
    {
        ArgumentNullException.ThrowIfNull(continuation);
        _uiContext.Post(_invokeContinuation, continuation);
    }

    public void UnsafeOnCompleted(Action continuation)
    {
        OnCompleted(continuation);
    }

    public void GetResult()
    {
    }
}
