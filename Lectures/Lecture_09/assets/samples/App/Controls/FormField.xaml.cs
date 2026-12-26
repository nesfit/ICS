namespace Lecture09.Controls;

/// <summary>
/// One line of a form: a title, an entry and an error below it.
/// </summary>
public partial class FormField : ContentView
{
    public FormField() => InitializeComponent();

    #region title
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(FormField), "");

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
    #endregion

    #region text
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(FormField), "",
            defaultBindingMode: BindingMode.TwoWay);

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
    #endregion

    #region error
    public static readonly BindableProperty ErrorProperty =
        BindableProperty.Create(nameof(Error), typeof(string), typeof(FormField),
            propertyChanged: (field, _, _) => ((FormField)field).ShowError());

    public string? Error
    {
        get => (string?)GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    private void ShowError() => ErrorLabel.IsVisible = !string.IsNullOrEmpty(Error);
    #endregion
}
