namespace Lecture10.Tests;

public class Async
{
    [Fact]
    public async Task Order_of_the_code()
    {
        var log = new List<string>();
        var network = new TaskCompletionSource();

        #region order
        async Task LoadAsync()
        {
            log.Add("B");
            await network.Task;
            log.Add("C");
        }

        log.Add("A");
        var task = LoadAsync();
        log.Add("D");
        #endregion
        network.SetResult();
        await task;
        log.Add("E");

        Assert.Equal(["A", "B", "D", "C", "E"], log);
    }

    [Fact]
    public async Task Exception_waits_in_the_task()
    {
        #region exception
        var task = LoadAsync();             // nothing is thrown here

        try
        {
            await task;                     // here
        }
        catch (HttpRequestException e)
        {
            Assert.Equal("No connection", e.Message);
        }
        #endregion

        Assert.Equal(TaskStatus.Faulted, task.Status);

        static async Task LoadAsync()
        {
            await Task.Yield();
            throw new HttpRequestException("No connection");
        }
    }

    [Fact]
    public async Task Cancellation()
    {
        #region source
        using var cancellation = new CancellationTokenSource();

        var import = ImportAsync(cancellation.Token);
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => import);
        #endregion

        Assert.Equal(TaskStatus.Canceled, import.Status);
    }

    #region token
    private static async Task ImportAsync(CancellationToken cancellationToken)
    {
        foreach (var picture in Enumerable.Range(1, 100))
        {
            await DownloadAsync(picture, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Shrink(picture);
        }
    }
    #endregion

    private static Task DownloadAsync(int picture, CancellationToken cancellationToken)
        => Task.Delay(10, cancellationToken);

    private static void Shrink(int picture) => _ = picture / 2;

    [Fact]
    public async Task Time_limit()
    {
        var url = 1;
        var timedOut = false;

        #region limit
        using var limit = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        try
        {
            await SlowDownloadAsync(url, limit.Token);
        }
        catch (OperationCanceledException) when (limit.IsCancellationRequested)
        {
            timedOut = true;
        }
        #endregion

        Assert.True(timedOut);

        #region wait-async
        var download = SlowDownloadAsync(url, CancellationToken.None);
        await Assert.ThrowsAsync<TimeoutException>(
            () => download.WaitAsync(TimeSpan.FromMilliseconds(50)));

        Assert.False(download.IsCompleted);     // it is still running
        #endregion
    }

    private static Task SlowDownloadAsync(int url, CancellationToken cancellationToken)
        => Task.Delay(TimeSpan.FromSeconds(2 * url), cancellationToken);

    #region value-task
    private readonly Dictionary<int, string> _cache = [];

    public async ValueTask<string> GetNameAsync(int id)
    {
        if (_cache.TryGetValue(id, out var name))
            return name;                    // no waiting, no new object

        return _cache[id] = await LoadNameAsync(id);
    }
    #endregion

    private static async Task<string> LoadNameAsync(int id)
    {
        await Task.Yield();
        return $"name {id}";
    }

    [Fact]
    public async Task ValueTask_from_a_cache_is_finished_at_once()
    {
        await GetNameAsync(1);

        Assert.True(GetNameAsync(1).IsCompletedSuccessfully);
    }
}
