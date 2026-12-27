using System.Diagnostics;

int[] pictures = [.. Enumerable.Range(0, 2_000)];
int[] numbers = [.. Enumerable.Range(0, 1_000)];
Console.WriteLine($"{Environment.ProcessorCount} processors");

Measure("Pictures, serial  ", () => pictures.Sum(Shrink));
Measure("Pictures, parallel", () => pictures.AsParallel().Sum(Shrink));
Measure("Numbers, serial   ", () => numbers.Sum(Twice));
Measure("Numbers, parallel ", () => numbers.AsParallel().Sum(Twice));

static double Shrink(int picture) => Enumerable.Range(picture, 100_000).Sum(x => Math.Sqrt(x));
static double Twice(int number) => number * 2;

static void Measure(string name, Func<double> compute)
{
    compute();                                      // the first run is always slower
    var clock = Stopwatch.StartNew();
    compute();
    Console.WriteLine($"{name}: {clock.Elapsed.TotalMilliseconds,9:N3} ms");
}
