using System.Collections.Concurrent;

namespace Lecture10.Tests;

/// <summary>
/// A window has one thread that takes work from a queue. This is the same thing without a window.
/// </summary>
#region ui-thread
public class UiThread : SynchronizationContext
{
    private readonly ConcurrentQueue<Action> _queue = new();

    // await calls this method to continue on the thread of the window
    public override void Post(SendOrPostCallback callback, object? state)
        => _queue.Enqueue(() => callback(state));

    public void Click(Action handler) => _queue.Enqueue(handler);
    #endregion

    public void Run(Func<bool> isDone)
    {
        var previous = Current;
        SetSynchronizationContext(this);
        try
        {
            while (!isDone())
                if (_queue.TryDequeue(out var action))
                    action();
        }
        finally
        {
            SetSynchronizationContext(previous);
        }
    }
}
