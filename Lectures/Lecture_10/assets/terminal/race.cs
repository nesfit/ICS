var counter = new Counter();

Parallel.For(0, 1_000_000, _ => counter.Increment());

Console.WriteLine($"{counter.Count:N0} of 1 000 000");

class Counter
{
    readonly Lock _lock = new();
    public int Count { get; private set; }

    public void Increment()
    {
        Count++;
    }
}
