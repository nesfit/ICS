namespace Lecture12.Patterns;

#region classic
public sealed class Settings
{
    public static Settings Instance { get; } = new();

    private Settings() { }

    public string Language { get; set; } = "en";
}
#endregion
