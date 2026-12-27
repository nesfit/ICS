namespace Lecture11.Portable;

public static class RecipeName
{
    #region condition
    public static bool IsValid(string name)
    {
#if NET
        ReadOnlySpan<char> forbidden = "<>|";
        return !name.AsSpan().ContainsAny(forbidden);   // fast, only in new .NET
#else
        return name.IndexOfAny(['<', '>', '|']) < 0;    // works everywhere
#endif
    }
    #endregion

    public static string BuiltFor =>
#if NET
        ".NET";
#elif NETSTANDARD
        ".NET Standard";
#endif
}
