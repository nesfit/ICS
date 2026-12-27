using System.Diagnostics;

Console.WriteLine($"{Environment.ProcessorCount} processors");
await Measure("blocking", () => Task.Run(() => Thread.Sleep(1000)));
await Measure("waiting ", () => Task.Run(() => Task.Delay(1000)));

static async Task Measure(string name, Func<Task> work)
{
    var clock = Stopwatch.StartNew();
    await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => work()));
    Console.WriteLine($"{name}: {clock.ElapsedMilliseconds} ms, {ThreadPool.ThreadCount} threads");
}
