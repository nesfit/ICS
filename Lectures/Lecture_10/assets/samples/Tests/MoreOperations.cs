using System.Threading.Channels;

namespace Lecture10.Tests;

/// <summary>More asynchronous operations at the same time.</summary>
public class MoreOperations(ITestOutputHelper output)
{
    private int _running;
    private int _most;

    private async Task<string> DownloadAsync(string name, CancellationToken cancellationToken = default)
    {
        var running = Interlocked.Increment(ref _running);
        lock (output)
            _most = Math.Max(_most, running);
        await Task.Delay(10, cancellationToken);
        Interlocked.Decrement(ref _running);

        return name.StartsWith('!') ? throw new HttpRequestException($"{name} was not found.") : name;
    }

    [Fact]
    public async Task Together()
    {
        #region when-all
        var soup = DownloadAsync("soup.jpg");
        var cake = DownloadAsync("cake.jpg");
        var lemonade = DownloadAsync("lemonade.jpg");

        string[] pictures = await Task.WhenAll(soup, cake, lemonade);
        #endregion

        Assert.Equal(["soup.jpg", "cake.jpg", "lemonade.jpg"], pictures);
    }

    [Fact]
    public async Task WhenAll_throws_only_the_first_exception()
    {
        #region failures
        Task[] downloads = [DownloadAsync("soup.jpg"), DownloadAsync("!cake.jpg"), DownloadAsync("!tea.jpg")];

        try
        {
            await Task.WhenAll(downloads);
        }
        catch (HttpRequestException)            // only the first one
        {
            foreach (var failed in downloads.Where(download => download.IsFaulted))
                output.WriteLine(failed.Exception!.InnerException!.Message);
        }
        #endregion

        Assert.Equal(2, downloads.Count(download => download.IsFaulted));
    }

    [Fact]
    public async Task Not_more_than_four_at_once()
    {
        var names = Enumerable.Range(0, 100).Select(i => $"{i}.jpg").ToList();
        var cancellationToken = CancellationToken.None;

        #region for-each-async
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 4,
            CancellationToken = cancellationToken,
        };

        await Parallel.ForEachAsync(names, options, async (name, token) =>
        {
            await DownloadAsync(name, token);
        });
        #endregion

        Assert.InRange(_most, 1, 4);
    }

    #region aggregator
    private record Answer(string Name, string? Picture, string? Error);

    private async Task<Answer> TryDownloadAsync(string name, CancellationToken cancellationToken)
    {
        try
        {
            return new Answer(name, await DownloadAsync(name, cancellationToken), Error: null);
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException)
        {
            return new Answer(name, Picture: null, e.Message);
        }
    }
    #endregion

    [Fact]
    public async Task One_failure_does_not_destroy_the_rest()
    {
        var names = new[] { "soup.jpg", "!cake.jpg", "tea.jpg" };

        #region aggregate
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(2));

        Answer[] answers = await Task.WhenAll(names.Select(name => TryDownloadAsync(name, limit.Token)));

        var pictures = answers.Where(answer => answer.Error is null).ToList();
        #endregion

        Assert.Equal(2, pictures.Count);
    }

    [Fact]
    public async Task Producer_and_consumers()
    {
        var names = Enumerable.Range(0, 40).Select(i => $"{i}.jpg").ToList();
        var stored = 0;

        #region channel
        var channel = Channel.CreateBounded<string>(capacity: 10);

        var producer = Task.Run(async () =>
        {
            try
            {
                foreach (var name in names)
                    await channel.Writer.WriteAsync(await DownloadAsync(name));
            }
            finally { channel.Writer.Complete(); }
        });

        var consumers = Enumerable.Range(0, 4).Select(_ => Task.Run(async () =>
        {
            await foreach (var picture in channel.Reader.ReadAllAsync())
                Shrink(picture);
        }));
        await Task.WhenAll([producer, .. consumers]);
        #endregion

        Assert.Equal(40, stored);

        void Shrink(string picture) => Interlocked.Increment(ref stored);
    }

    [Fact]
    public async Task Failed_producer_does_not_stop_the_consumer()
    {
        var channel = Channel.CreateBounded<int>(capacity: 2);

        var producer = Task.Run(async () =>
        {
            try
            {
                await channel.Writer.WriteAsync(1);
                throw new HttpRequestException("The server does not respond.");
            }
            finally { channel.Writer.Complete(); }
        });
        var consumer = Task.Run(async () => await channel.Reader.ReadAllAsync().CountAsync());

        await Assert.ThrowsAsync<HttpRequestException>(
            () => Task.WhenAll(producer, consumer).WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal(1, await consumer);
    }

    [Fact]
    public async Task A_full_channel_stops_the_producer()
    {
        var channel = Channel.CreateBounded<int>(capacity: 2);

        await channel.Writer.WriteAsync(1);
        await channel.Writer.WriteAsync(2);
        var third = channel.Writer.WriteAsync(3).AsTask();

        Assert.False(third.IsCompleted);

        await channel.Reader.ReadAsync();
        await third;
    }

    [Fact]
    public async Task In_the_order_of_finishing()
    {
        var finished = new List<string>();
        Task<string>[] downloads = [DownloadAsync("soup.jpg"), DownloadAsync("cake.jpg")];

        #region when-each
        await foreach (var download in Task.WhenEach(downloads))
        {
            finished.Add(await download);
        }
        #endregion

        Assert.Equal(2, finished.Count);
    }

    [Fact]
    public async Task Gate_from_a_semaphore()
    {
        var names = Enumerable.Range(0, 50).Select(i => $"{i}.jpg");

        #region gate
        var gate = new SemaphoreSlim(4);        // four may be inside

        await Task.WhenAll(names.Select(async name =>
        {
            await gate.WaitAsync();
            try
            {
                await DownloadAsync(name);
            }
            finally
            {
                gate.Release();
            }
        }));
        #endregion

        Assert.InRange(_most, 1, 4);
    }
}
