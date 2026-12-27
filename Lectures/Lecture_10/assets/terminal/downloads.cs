using System.Diagnostics;

string[] names = ["soup", "cake", "tea", "salad", "bread", "pizza"];
var clock = Stopwatch.StartNew();

foreach (var name in names)
    await DownloadAsync(name);
Print("one by one");

await Task.WhenAll(names.Select(DownloadAsync));
Print("all together");

var three = new ParallelOptions { MaxDegreeOfParallelism = 3 };
await Parallel.ForEachAsync(names, three, async (name, _) => await DownloadAsync(name));
Print("three at once");

static Task DownloadAsync(string name) => Task.Delay(500);

void Print(string what)
{
    Console.WriteLine($"{what,-14} {clock.ElapsedMilliseconds,5} ms");
    clock.Restart();
}
