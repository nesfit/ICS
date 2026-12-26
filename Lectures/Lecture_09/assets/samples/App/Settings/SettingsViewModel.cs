using CommunityToolkit.Mvvm.ComponentModel;
using Lecture09.Services;

namespace Lecture09.Settings;

public partial class SettingsViewModel : ObservableObject
{
    public string[] Languages { get; } = ["en", "cs"];

    [ObservableProperty]
    public partial string Language { get; set; } = "en";

    partial void OnLanguageChanged(string value) => Translator.Instance.ChangeLanguage(value);

    #region theme
    [ObservableProperty]
    public partial bool IsDark { get; set; }

    partial void OnIsDarkChanged(bool value)
        => Microsoft.Maui.Controls.Application.Current!.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
    #endregion
}
