using System.Collections.Concurrent;

namespace Lecture10.Tests;

public class SharedData(ITestOutputHelper output)
{
    [Fact]
    public void Without_a_lock_some_changes_may_be_lost()
    {
        #region race
        var counter = new Counter();

        Parallel.For(0, 1_000_000, _ => counter.Increment());
        #endregion

        output.WriteLine($"{counter.Count} of 1 000 000");

        // Nearly always less than a million, but nobody guarantees it: once it was exactly a million on a server.
        // A race can not be tested by luck, see the next test.
        Assert.InRange(counter.Count, 1, 1_000_000);
    }

    [Fact]
    public void Two_threads_that_meet_lose_a_change()
    {
        var count = 5;

        #region meeting
        using var bothHaveRead = new Barrier(2);

        void Increment()
        {
            var read = count;
            bothHaveRead.SignalAndWait();       // both wait here for each other
            count = read + 1;
        }

        Parallel.Invoke(Increment, Increment);
        #endregion

        Assert.Equal(6, count);     // and it should be 7
    }

    [Fact]
    public void With_a_lock_nothing_is_lost()
    {
        var locked = new LockedCounter();
        var interlocked = new InterlockedCounter();

        Parallel.For(0, 1_000_000, _ =>
        {
            locked.Increment();
            interlocked.Increment();
        });

        Assert.Equal(1_000_000, locked.Count);
        Assert.Equal(1_000_000, interlocked.Count);
    }

    [Fact]
    public void Concurrent_collections()
    {
        #region concurrent
        var results = new ConcurrentBag<int>();
        Parallel.For(0, 100_000, i => results.Add(i));

        var letters = new ConcurrentDictionary<char, int>();
        Parallel.ForEach("lemonade", letter =>
            letters.AddOrUpdate(letter, 1, (_, count) => count + 1));
        #endregion

        Assert.Equal(100_000, results.Count);
        Assert.Equal(2, letters['e']);
    }

    [Fact]
    public void A_dictionary_can_still_be_used_wrongly()
    {
        var prices = new ConcurrentDictionary<string, int>();

        #region get-or-add
        // wrong: another thread can add the key between the two lines
        if (!prices.ContainsKey("lemon"))
            prices["lemon"] = LoadPrice("lemon");

        // correct: one operation
        var price = prices.GetOrAdd("lemon", LoadPrice);
        #endregion

        Assert.Equal(5, price);
    }

    private static int LoadPrice(string name) => name.Length;

    [Fact]
    public async Task Semaphore_can_be_awaited()
    {
        var file = new SafeFile();

        await Task.WhenAll(Enumerable.Range(0, 50).Select(i => file.AppendAsync($"line {i}")));

        Assert.Equal(50, file.Lines.Count);
        Assert.Equal(1, file.MostWritersAtOnce);
    }

    private class SafeFile
    {
        private int _writers;

        public List<string> Lines { get; } = [];

        public int MostWritersAtOnce { get; private set; }

        #region semaphore
        private readonly SemaphoreSlim _gate = new(1);

        public async Task AppendAsync(string line)
        {
            await _gate.WaitAsync();
            try
            {
                await WriteAsync(line);
            }
            finally
            {
                _gate.Release();
            }
        }
        #endregion

        private async Task WriteAsync(string line)
        {
            MostWritersAtOnce = Math.Max(MostWritersAtOnce, Interlocked.Increment(ref _writers));
            await Task.Yield();
            Lines.Add(line);
            Interlocked.Decrement(ref _writers);
        }
    }

    [Fact]
    public void Mutex_works_between_processes()
    {
        var name = $"cz.vut.fit.ics.{Guid.NewGuid()}";

        #region mutex
        using var mutex = new Mutex(initiallyOwned: true, name, out var isFirst);

        if (!isFirst)
            return;     // the application is already running
        #endregion

        using var second = new Mutex(initiallyOwned: true, name, out var secondIsFirst);
        Assert.False(secondIsFirst);
        mutex.ReleaseMutex();
    }

    [Fact]
    public void Deadlock()
    {
        var fridge = new Lock();
        var stove = new Lock();
        using var bothHaveOne = new Barrier(2);
        var finished = 0;

        // The same as on the slide, only with a time limit, so that the test ends.
        void Work(Lock first, Lock second)
        {
            lock (first)
            {
                bothHaveOne.SignalAndWait();
                if (second.TryEnter(TimeSpan.FromMilliseconds(300)))
                {
                    second.Exit();
                    Interlocked.Increment(ref finished);
                }

                bothHaveOne.SignalAndWait();
            }
        }

        var cook = new Thread(() => Work(fridge, stove));
        var helper = new Thread(() => Work(stove, fridge));
        cook.Start();
        helper.Start();
        cook.Join();
        helper.Join();

        Assert.Equal(0, finished);
    }
}
