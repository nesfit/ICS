using Xunit;

namespace Lecture02.Tests;

// Code for the questions "What does it print?".
public class Questions
{
    #region hiding
    class Animal
    {
        public virtual string Cry() => "...";
        public string Kind() => "animal";
    }

    class Dog : Animal
    {
        public override string Cry() => "Woof!";
        public new string Kind() => "dog";
    }
    #endregion

    [Fact]
    public void Hiding()
    {
        #region hiding-use
        Animal pet = new Dog();
        string text = $"{pet.Cry()} {pet.Kind()}";
        #endregion

        Assert.Equal("Woof! animal", text);
        Assert.Equal("dog", new Dog().Kind());
    }

    #region constructor
    abstract class Pet
    {
        public string Label { get; }
        protected Pet() { Label = Describe(); }
        protected abstract string Describe();
    }

    class Cat : Pet
    {
        private readonly string _name;
        public Cat(string name) { _name = name; }
        protected override string Describe() => $"Cat {_name}";
    }
    #endregion

    [Fact]
    public void VirtualCallInConstructor()
    {
        #region constructor-use
        string label = new Cat("Tom").Label;
        #endregion

        Assert.Equal("Cat ", label);
    }

    [Fact]
    public void LambdasInLoop()
    {
        #region loop
        List<Func<int>> functions = [];

        for (var i = 0; i < 3; i++)
            functions.Add(() => i);

        foreach (var function in functions)
            Console.Write(function());
        #endregion

        Assert.Equal([3, 3, 3], functions.Select(function => function()));

        functions.Clear();
        #region loop-fixed
        for (var i = 0; i < 3; i++)
        {
            var copy = i;                   // a new variable in every step
            functions.Add(() => copy);
        }
        #endregion

        Assert.Equal([0, 1, 2], functions.Select(function => function()));

        functions.Clear();
        foreach (var i in new[] { 0, 1, 2 })
            functions.Add(() => i);
        Assert.Equal([0, 1, 2], functions.Select(function => function()));
    }
}
