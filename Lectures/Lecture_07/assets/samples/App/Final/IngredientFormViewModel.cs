using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lecture07.Application;

namespace Lecture07.Final;

public partial class IngredientFormViewModel(
    IngredientService service, INavigationService navigation, IMessenger messenger) : ObservableObject
{
    #region name
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    public partial string Name { get; set; } = "";

    private bool CanSave() => Name != "";
    #endregion

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    #region save
    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        var result = await service.CreateAsync(Name);
        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        messenger.Send(new IngredientsChangedMessage());
        await navigation.GoBackAsync();
    }
    #endregion
}
