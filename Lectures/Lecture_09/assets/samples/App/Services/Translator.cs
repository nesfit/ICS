using System.ComponentModel;
using System.Globalization;
using Lecture09.Resources.Texts;

namespace Lecture09.Services;

#region translator
public class Translator : INotifyPropertyChanged
{
    public static Translator Instance { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public string this[string key] => Texts.ResourceManager.GetString(key, Texts.Culture) ?? key;

    public void ChangeLanguage(string language)
    {
        Texts.Culture = new CultureInfo(language);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }
}
#endregion

#region extension
[ContentProperty(nameof(Key))]
[AcceptEmptyServiceProvider]
public class TranslateExtension : IMarkupExtension<BindingBase>
{
    public string Key { get; set; } = "";

    public BindingBase ProvideValue(IServiceProvider serviceProvider)
        => new Binding($"[{Key}]", source: Translator.Instance);

    object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
        => ProvideValue(serviceProvider);
}
#endregion
