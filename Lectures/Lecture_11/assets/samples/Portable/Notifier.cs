namespace Lecture11.Portable;

public static class Notifier
{
    #region platform
    public static string Notify()
    {
#if NET
        if (OperatingSystem.IsWindows())
        {
            Console.Beep(440, 200);         // exists only on Windows
            return "beep";
        }
#endif
        return "nothing";
    }
    #endregion
}
