namespace Examples;

#region pet
public abstract class Pet : Animal
{
    public string Name { get; }

    protected Pet(string name)
    {
        Name = name;
    }

    public override string Describe() => $"{Name}: {base.Describe()}";
}
#endregion
