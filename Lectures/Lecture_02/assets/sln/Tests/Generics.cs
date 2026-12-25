using Examples;
using Xunit;

namespace Lecture02.Tests;

public class Generics
{
    [Fact]
    public void ObjectStack()
    {
        #region object-use
        var stack = new ObjectStack();
        stack.Push("text");         // a mistake, but the compiler accepts it

        Assert.Throws<InvalidCastException>(() => (int)stack.Pop());
        #endregion
    }

    [Fact]
    public void GenericStack()
    {
        #region generic-use
        var stack = new SimpleStack<int>();
        // stack.Push("text");      // error: string is not int
        stack.Push(5);

        int number = stack.Pop();   // no cast
        Assert.Equal(5, number);
        #endregion
    }

    [Fact]
    public void OpenAndClosedTypes()
    {
        #region open-closed
        var numbers = new SimpleStack<int>();        // closed types: T is known
        var texts = new SimpleStack<string>();
        // var stack = new SimpleStack<T>();         // error: what is T here?

        Assert.NotEqual(numbers.GetType(), texts.GetType());
        Assert.Equal("SimpleStack", nameof(SimpleStack<>));
        #endregion
    }

    #region method
    static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);
    #endregion

    #region constraint
    static T Largest<T>(IEnumerable<T> items) where T : IComparable<T>
    {
        var largest = items.First();
        foreach (var item in items)
            if (item.CompareTo(largest) > 0)     // allowed by the constraint
                largest = item;

        return largest;
    }
    #endregion

    [Fact]
    public void Methods()
    {
        #region method-use
        var (a, b) = ("tea", "coffee");
        Swap(ref a, ref b);         // the compiler infers Swap<string>

        Assert.Equal("coffee", a);
        #endregion

        Assert.Equal(3, Largest([1, 3, 2]));
        Assert.Equal("tea", Largest(["coffee", "tea"]));
    }

    [Fact]
    public void Variance()
    {
        #region variance
        // Covariance (out T): a source of dogs is a source of animals.
        IEnumerable<Dog> dogs = [new Dog("Rex")];
        IEnumerable<Animal> animals = dogs;

        // Contravariance (in T): who can handle any animal can handle a dog.
        Action<Animal> feed = animal => Console.WriteLine($"feeding {animal.Cry()}");
        Action<Dog> feedDog = feed;

        // Invariance: List<Dog> is not List<Animal>, somebody could add a cat.
        // List<Animal> list = new List<Dog>();     // error
        #endregion

        Assert.Single(animals);
        feedDog(new Dog("Rex"));
    }

    [Fact]
    public void Boxing()
    {
        #region boxing
        int number = 123;
        object box = number;        // boxing: a copy on the heap
        number = 456;

        Assert.Equal(123, (int)box);    // unboxing: must be the exact type
        Assert.Throws<InvalidCastException>(() => (long)box);
        #endregion
    }
}
