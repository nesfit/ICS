namespace Lecture12.Patterns;

#region library
// A class from a library. We can not change it.
public class AmericanScale(double ounces)
{
    public double ReadOunces() => ounces;
}
#endregion

#region adapter
public interface IScale
{
    int Grams { get; }
}

public class ScaleAdapter(AmericanScale scale) : IScale
{
    public int Grams => (int)Math.Round(scale.ReadOunces() * 28.35);
}
#endregion
