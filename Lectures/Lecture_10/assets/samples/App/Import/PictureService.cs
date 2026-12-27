namespace Lecture10.Import;

/// <summary>
/// Stands for a real import of pictures: downloading only waits, shrinking uses the processor.
/// </summary>
public class PictureService(Action<int>? onShrink = null)
{
    public const int Count = 8;

    public async Task<int> DownloadAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
        return Count;
    }

    public void ShrinkAll()
    {
        for (var picture = 0; picture < Count; picture++)
            Shrink(picture);
    }

    private double Shrink(int picture)
    {
        if (onShrink is not null)
        {
            onShrink(picture);
            return 0;
        }

        var result = 0.0;
        for (var i = 0; i < 200_000_000; i++)
            result += Math.Sqrt(picture + i);
        return result;
    }
}
