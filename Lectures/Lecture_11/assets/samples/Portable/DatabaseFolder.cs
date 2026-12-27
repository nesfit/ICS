using System.Runtime.CompilerServices;

namespace Lecture11.Portable;

public static class DatabaseFolder
{
    #region source
    public static string NextToSource([CallerFilePath] string sourceFile = "")
        => Path.GetDirectoryName(sourceFile)!;
    #endregion

    #region user
    public static string OfUser()
    {
        var data = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.Create);

        return Directory.CreateDirectory(Path.Combine(data, "CookBook")).FullName;
    }
    #endregion
}
