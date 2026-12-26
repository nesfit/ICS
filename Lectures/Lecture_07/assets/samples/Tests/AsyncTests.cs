using System.Collections.Concurrent;
using CommunityToolkit.Mvvm.Input;

namespace Lecture07.Tests;

public class AsyncTests
{
    /// <summary>
    /// The user interface has one thread that takes work from a queue. This is the same thing without a window.
    /// </summary>
    private class UiThread : SynchronizationContext
    {
        private readonly ConcurrentQueue<Action> _queue = new();

        public override void Post(SendOrPostCallback callback, object? state) => _queue.Enqueue(() => callback(state));

        public void Click(Action handler) => _queue.Enqueue(handler);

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

    [Fact]
    public void Blocking_StopsEverythingElse()
    {
        List<string> log = [];
        var ui = new UiThread();
        ui.Click(() => { log.Add("start"); Thread.Sleep(50); log.Add("end"); });
        ui.Click(() => log.Add("redraw"));

        ui.Run(() => log.Count == 3);

        Assert.Equal(["start", "end", "redraw"], log);
    }

    [Fact]
    public void Await_LetsTheThreadWork_AndReturnsToIt()
    {
        List<string> log = [];
        var thread = 0;
        var ui = new UiThread();
        ui.Click(async void () =>
        {
            log.Add("start");
            await Task.Delay(50);
            log.Add("end");
            thread = Environment.CurrentManagedThreadId;
        });
        ui.Click(() => log.Add("redraw"));

        ui.Run(() => log.Count == 3);

        Assert.Equal(["start", "redraw", "end"], log);
        Assert.Equal(Environment.CurrentManagedThreadId, thread);
    }

    private static async void SaveVoid()
    {
        await Task.Yield();
        throw new InvalidOperationException("Not saved.");
    }

    private static async Task SaveTask()
    {
        await Task.Yield();
        throw new InvalidOperationException("Not saved.");
    }

    [Fact]
    public void AsyncVoid_ExceptionGoesPastCatch()
    {
        var caught = false;
        var ui = new UiThread();
        ui.Click(() =>
        {
            try { SaveVoid(); }
            catch (InvalidOperationException) { caught = true; }
        });

        // The exception falls out of the loop of the user interface: the application ends.
        Assert.Throws<InvalidOperationException>(() => ui.Run(() => false));
        Assert.False(caught);
    }

    [Fact]
    public async Task AsyncTask_ExceptionCanBeCaught()
        => await Assert.ThrowsAsync<InvalidOperationException>(SaveTask);

    [Fact]
    public void Command_ExceptionEndsTheApplicationToo()
    {
        var command = new AsyncRelayCommand(SaveTask);
        var ui = new UiThread();
        ui.Click(() => command.Execute(null));

        Assert.Throws<InvalidOperationException>(() => ui.Run(() => false));
    }

    [Fact]
    public void Command_IgnoresSecondClick()
    {
        var work = new TaskCompletionSource();
        var command = new AsyncRelayCommand(() => work.Task);

        command.Execute(null);

        Assert.True(command.IsRunning);
        Assert.False(command.CanExecute(null));

        // Execute is async void and xUnit waits until it ends.
        work.SetResult();
    }
}
