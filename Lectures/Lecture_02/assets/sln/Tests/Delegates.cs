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
        int[] squares = Apply([1, 2, 3], Square);

        Assert.Equal([1, 4, 9], squares);
        #endregion

        #region method-to-lambda
        int[] named = Apply([1, 2, 3], Square);          // a method with a name
        int[] lambda = Apply([1, 2, 3], x => x * x);     // the same written in place
        int[] doubled = Apply([1, 2, 3], x => x * 2);    // something else, no new method
        #endregion

        Assert.Equal(named, lambda);
        Assert.Equal([2, 4, 6], doubled);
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

    #region counter-wrong
    static Func<int> CreateWrongCounter() => () =>
    {
        var count = 0;                       // created again by every call
        return ++count;
    };
    #endregion

    [Fact]
    public void WrongCounter()
    {
        #region counter-wrong-use
        var next = CreateWrongCounter();
        Assert.Equal(1, next());
        Assert.Equal(1, next());
        #endregion
    }

    #region progress
    delegate void ProgressReporter(int percent);

    static void DoTheHardWork(ProgressReporter report)
    {
        for (var i = 1; i <= 10; i++)
        {
            Thread.Sleep(10);                // hard work
            report(i * 10);
        }
    }
    #endregion

    #region reporters
    static void WriteToConsole(int percent)
        => Console.WriteLine($"{percent} %");

    static void WriteToFile(int percent)
        => File.WriteAllText("progress.txt", $"{percent} %");
    #endregion

    [Fact]
    public void Multicast()
    {
        #region multicast
        ProgressReporter? report = WriteToConsole;
        report += WriteToFile;               // now it holds two methods

        DoTheHardWork(report);               // both are called, in this order

        Assert.Equal("100 %", File.ReadAllText("progress.txt"));
        #endregion

        report -= WriteToConsole;
        report -= WriteToFile;
        Assert.Null(report);
    }

    #region other-type
    delegate int Calculation(int x);         // the same signature as Transformer
    #endregion

    [Fact]
    public void Comparison()
    {
        #region comparison
        Transformer first = Square;
        Transformer second = Square;
        Assert.True(first == second);        // the same methods in the same order

        // Calculation other = first;        // error: a different type
        Calculation other = first.Invoke;    // a new delegate that calls the first one
        #endregion

        Assert.Equal(9, other(3));
    }

    [Fact]
    public void MethodAndTarget()
    {
        #region target
        var circle = new Circle(1);
        Func<double> area = circle.Area;

        Assert.Equal("Area", area.Method.Name);
        Assert.Same(circle, area.Target);    // the delegate keeps the object alive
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
