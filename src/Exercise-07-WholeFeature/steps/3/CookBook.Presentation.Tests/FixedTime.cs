namespace CookBook.Presentation.Tests;

/// <summary>
/// Time that stands still. Every test runs on 26 April 2027.
/// </summary>
public class FixedTime : TimeProvider
{
    public static readonly DateOnly Today = new(2027, 4, 26);

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(Today, new TimeOnly(19, 0), TimeSpan.Zero);
}
