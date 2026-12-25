namespace Examples;

#region shape
public abstract class Shape
{
    public string Name { get; }

    protected Shape(string name) { Name = name; }

    public abstract double Area();

    public virtual string Describe() => $"{Name}, area {Area()}";
}
#endregion
