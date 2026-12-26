namespace Lecture09.Traps;

/// <summary>
/// A control with two mistakes that students make most often. The tests show what they cause.
/// </summary>
public class BrokenField : ContentView
{
    public Entry Input { get; } = new();

    #region context
    public BrokenField()
    {
        Input.SetBinding(Entry.TextProperty, static (BrokenField field) => field.Text);
        Content = Input;
        BindingContext = this;
    }
    #endregion

    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(BrokenField), "");

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}
