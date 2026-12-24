namespace Examples;

#region definitions
public interface IFlying
{
    int MaxAltitude { get; }
    string Fly();
}

public interface ISwimming
{
    string Swim();
}
#endregion

#region duck
public class Duck : Animal, IFlying, ISwimming
{
    public int MaxAltitude => 6000;

    public override string Cry() => "Quack!";
    public string Fly() => "flying south";
    public string Swim() => "swimming";
}
#endregion

#region drone
public class Drone : IFlying       // not an animal, but it can fly
{
    public int MaxAltitude => 120;

    public string Fly() => "buzzing";
}
#endregion
