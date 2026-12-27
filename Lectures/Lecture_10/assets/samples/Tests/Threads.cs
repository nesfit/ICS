namespace Lecture10.Tests;

public class Threads(ITestOutputHelper output)
{
    [Fact]
    public void Start_a_thread_and_wait_for_it()
    {
        var log = new List<string>();

        #region thread
        var thread = new Thread(() =>
        {
            Thread.Sleep(200);          // some work
            log.Add("thread");
        });

        thread.Start();
        log.Add("main");
        thread.Join();
        log.Add("end");
        #endregion

        Assert.Equal(["main", "thread", "end"], log);
    }

    [Fact]
    public void Foreground_and_background()
    {
        var foreground = new Thread(() => { });
        var fromPool = false;
        using var done = new ManualResetEventSlim();
        ThreadPool.QueueUserWorkItem(_ =>
        {
            fromPool = Thread.CurrentThread.IsBackground && Thread.CurrentThread.IsThreadPoolThread;
            done.Set();
        });
        done.Wait();

        Assert.False(foreground.IsBackground);
        Assert.True(fromPool);
    }

    [Fact]
    public async Task Work_for_the_thread_pool()
    {
        #region pool
        ThreadPool.QueueUserWorkItem(_ => output.WriteLine("Hello from the pool"));

        Task<int> work = Task.Run(() => CountLetters("Lemonade"));
        int letters = await work;
        #endregion

        Assert.Equal(8, letters);
    }

    private static int CountLetters(string text) => text.Length;
}
