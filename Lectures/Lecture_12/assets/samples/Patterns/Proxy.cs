namespace Lecture12.Patterns;

public interface IPicture
{
    string Title { get; }
    byte[] Content { get; }
}

public class Picture(string title) : IPicture
{
    public static int Loaded;

    public string Title { get; } = title;
    public byte[] Content { get; } = Load();

    private static byte[] Load()
    {
        Interlocked.Increment(ref Loaded);
        return new byte[1000];
    }
}

#region proxy
public class PictureProxy(string title) : IPicture
{
    private Picture? _picture;

    public string Title => title;

    public byte[] Content => (_picture ??= new Picture(title)).Content;
}
#endregion
