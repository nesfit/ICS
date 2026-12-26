using CommunityToolkit.Mvvm.ComponentModel;

namespace Lecture07.Generated;

#region generated
public partial class IngredientFormViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; set; } = "";
}
#endregion

#region computed-wrong
public partial class ForgottenViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    public string Title => $"New ingredient: {Name}";
}
#endregion

#region computed
public partial class TitleViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    public partial string Name { get; set; } = "";

    public string Title => $"New ingredient: {Name}";
}
#endregion
