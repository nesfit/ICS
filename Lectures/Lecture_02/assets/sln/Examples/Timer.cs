namespace Examples;

#region full
public class CookingTimer
{
    private int _minutes;

    public int Minutes
    {
        get { return _minutes; }
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));
            _minutes = value;
        }
    }
}
#endregion

#region field-keyword
public class ShorterTimer
{
    public int Minutes
    {
        get;
        set => field = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }
}
#endregion
