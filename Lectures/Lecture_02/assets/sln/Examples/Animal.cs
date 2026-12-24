namespace Examples;

#region animal
public abstract class Animal
{
    public abstract string Cry();

    public virtual string Describe() => $"An animal that says {Cry()}";
}
#endregion
