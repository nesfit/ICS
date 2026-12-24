using Examples;
using Xunit;

namespace Lecture02.Tests;

public class Delegates
{
    #region transformer
    delegate int Transformer(int x);

    static int Square(int x) => x * x;
    #endregion

    [Fact]
    public void Delegate()
    {
        #region transformer-use
        Transformer transform = Square;      // no parentheses: the method is not called
        int result = transform(3);           // now it is

        Assert.Equal(9, result);
        #endregion
    }

    #region higher-order
    static int[] Apply(int[] numbers, Func<int, int> transform)
    {
        var result = new int[numbers.Length];
        for (var i = 0; i < numbers.Length; i++)
            result[i] = transform(numbers[i]);

        return result;
    }
    #endregion

    [Fact]
    public void HigherOrder()
    {
        #region higher-order-use
        Assert.Equal([1, 4, 9], Apply([1, 2, 3], Square));
        Assert.Equal([2, 4, 6], Apply([1, 2, 3], x => x * 2));
        #endregion
    }

    [Fact]
    public void Lambdas()
    {
        #region lambdas
        Func<int, int> square = x => x * x;
        Func<string, string, int> total = (a, b) => a.Length + b.Length;
        Func<int> answer = () => 42;
        Action<string> print = text =>
        {
            var line = $"> {text}";
            Console.WriteLine(line);
        };
        #endregion

        print("ok");
        Assert.Equal(9 + 10 + 42, square(3) + total("hello", "world") + answer());
    }

    [Fact]
    public void Closure()
    {
        #region closure
        var factor = 5;
        Func<int, int> multiply = n => n * factor;

        factor = 10;

        Assert.Equal(30, multiply(3));       // uses the current value
        #endregion
    }

    #region counter
    static Func<int> CreateCounter()
    {
        var count = 0;
        return () => ++count;
    }
    #endregion

    [Fact]
    public void Counter()
    {
        #region counter-use
        var next = CreateCounter();
        Assert.Equal(1, next());
        Assert.Equal(2, next());             // count still exists

        var another = CreateCounter();
        Assert.Equal(1, another());          // and has its own count
        #endregion
    }

    [Fact]
    public void Multicast()
    {
        #region multicast
        List<string> log = [];
        Action<int>? report = percent => log.Add($"console {percent}");
        report += percent => log.Add($"file {percent}");

        report(50);                          // calls both, in this order

        Assert.Equal(["console 50", "file 50"], log);
        #endregion
    }

    [Fact]
    public void Events()
    {
        #region event-use
        var stock = new Stock();
        List<decimal> prices = [];

        void OnPriceChanged(object? sender, PriceChangedEventArgs e)
            => prices.Add(e.NewPrice);

        stock.PriceChanged += OnPriceChanged;     // subscribe
        stock.ChangePrice(10);
        stock.PriceChanged -= OnPriceChanged;     // unsubscribe
        stock.ChangePrice(20);

        Assert.Equal([10m], prices);
        // stock.PriceChanged(stock, args);       // error: only Stock can raise it
        #endregion
    }
}
