using Examples;
using Xunit;

namespace Lecture02.Tests;

#region union
public record NotFound(string Name);

public union FindResult(Dog, NotFound);     // one of these types, nothing else
#endregion

public class Unions
{
    #region union-create
    static FindResult Find(string name)
    {
        if (name == "Rex")
            return new Dog(name);

        return new NotFound(name);
    }
    #endregion

    [Fact]
    public void Switch()
    {
        #region union-use
        string text = Find("Tom") switch
        {
            Dog dog => dog.Fetch(),
            NotFound missing => $"There is no {missing.Name}"
        };
        #endregion

        Assert.Equal("There is no Tom", text);
    }
}
