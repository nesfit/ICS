namespace Examples;

#region cat
public class Cat : Pet
{
    public int LivesLeft { get; }

    public Cat(string name, int livesLeft) : base(name)
    {
        LivesLeft = livesLeft;
    }

    public Cat(string name) : this(name, 9)
    {
    }

    public override string Cry() => "Meow!";
}
#endregion
