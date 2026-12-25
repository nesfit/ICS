protected override async Task LoadDataAsync()
{
    await base.LoadDataAsync();
    LoadLanguageSettings();
    LoadThemeSettings();
}
