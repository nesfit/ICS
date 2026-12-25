Animal rex = new Dog();
Console.WriteLine(rex.Cry());

abstract class Animal
{
    public abstract string Cry();
}

class Dog : Animal
{
    public override string Cry() => "Woof!";
}
