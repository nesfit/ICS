using Examples.First;
using Xunit;

namespace Lecture02.Tests;

public class FirstDog
{
    [Fact]
    public void EveryObjectHasItsOwnData()
    {
        #region first-dog
        var rex = new Dog();                         // an object
        var beth = new Dog { Breed = "Beagle" };     // another one

        rex.HaveBirthday();
        rex.HaveBirthday();

        Assert.True(rex.IsAdult());
        Assert.False(beth.IsAdult());                // has its own data
        #endregion
    }
}
