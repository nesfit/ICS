using CommunityToolkit.Mvvm.ComponentModel;

namespace Lecture09.Services;

#region user
public partial class CurrentUser : ObservableObject
{
    [ObservableProperty]
    public partial Guid? Id { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = "";
}
#endregion
