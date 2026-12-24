namespace Examples;

#region dog
public class Dog : Pet
{
    public Dog(string name) : base(name)
    {
    }

    public override string Cry() => "Woof!";

    public string Fetch() => $"{Name} brings the ball";
}
#endregion
