#region using
using System.Security.Cryptography;
#endregion
using Xunit;

namespace Tests;

public class Namespaces
{
    [Fact]
    public void FullName()
    {
        #region full-name
        System.Security.Cryptography.RSA rsa =
            System.Security.Cryptography.RSA.Create();
        #endregion

        Assert.NotNull(rsa);
    }

    [Fact]
    public void ShortName()
    {
        #region short-name
        RSA rsa = RSA.Create();
        #endregion

        Assert.NotNull(rsa);
    }
}
