using System.Diagnostics;
using System.Threading.Channels;

var clock = Stopwatch.StartNew();
var channel = Channel.CreateBounded<int>(capacity: 2);

var download = Task.Run(async () =>
{
    foreach (var picture in Enumerable.Range(1, 6))
    {
        await Task.Delay(100);                          // waits for the network
        await channel.Writer.WriteAsync(picture);       // waits when the channel is full
        Print($"downloaded {picture}");
    }
    channel.Writer.Complete();
});

await foreach (var picture in channel.Reader.ReadAllAsync())
{
    Thread.SpinWait(8_000_000);                         // computes
    Print($"                shrunk {picture}");
}

await download;

void Print(string text) => Console.WriteLine($"{clock.ElapsedMilliseconds,5} ms  {text}");
