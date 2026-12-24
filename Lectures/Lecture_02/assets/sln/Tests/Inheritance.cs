using Examples;
using Xunit;

namespace Lecture02.Tests;

public class Inheritance
{
    [Fact]
    public void Polymorphism()
    {
        #region polymorphism
        Animal[] animals = [new Dog("Rex"), new Cat("Tom"), new Duck()];

        List<string> cries = [];
        foreach (var animal in animals)
            cries.Add(animal.Cry());        // the object decides what runs

        Assert.Equal(["Woof!", "Meow!", "Quack!"], cries);
        #endregion

        Assert.Equal("Rex: An animal that says Woof!", animals[0].Describe());
    }

    [Fact]
    public void Casts()
    {
        #region casts
        Dog dog = new Dog("Rex");
        Animal animal = dog;                // upcast: always safe, implicit
        // animal.Fetch();                  // error: Animal has no Fetch

        Dog again = (Dog)animal;            // downcast: must be explicit
        Assert.Same(dog, again);            // still the same object

        Assert.Throws<InvalidCastException>(() => (Cat)animal);
        #endregion
    }

    [Fact]
    public void IsAndAs()
    {
        #region is-as
        Animal animal = new Dog("Rex");

        if (animal is Dog dog)              // tests the type and creates a variable
            Assert.Equal("Rex brings the ball", dog.Fetch());

        Cat? cat = animal as Cat;           // null if it is another type
        Assert.Null(cat);
        #endregion
    }

    #region patterns
    static string Greet(object? value) => value switch
    {
        null => "nobody",
        Cat { LivesLeft: 1 } cat => $"careful, {cat.Name}!",
        Pet pet => $"hello, {pet.Name}",
        IFlying { MaxAltitude: > 1000 } => "up there",
        _ => "who are you?"
    };
    #endregion

    [Fact]
    public void Patterns()
    {
        Assert.Equal("nobody", Greet(null));
        Assert.Equal("careful, Tom!", Greet(new Cat("Tom", 1)));
        Assert.Equal("hello, Tom", Greet(new Cat("Tom")));
        Assert.Equal("up there", Greet(new Duck()));
        Assert.Equal("who are you?", Greet(new Drone()));
    }

    [Fact]
    public void Interfaces()
    {
        #region interfaces
        IFlying[] flying = [new Duck(), new Drone()];

        foreach (var item in flying)
            Console.WriteLine($"{item.Fly()}, max. {item.MaxAltitude} m");
        #endregion

        Assert.Equal("swimming", new Duck().Swim());
    }
}
