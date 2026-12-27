using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Lecture07.Application;
using Microsoft.Extensions.Logging;

namespace Lecture07.Safe;

/// <summary>The list again, now an unexpected exception does not end the application.</summary>
public partial class IngredientListViewModel(
    IngredientService service, ILogger<IngredientListViewModel> logger) : ViewModelBase(logger)
{
    public ObservableCollection<IngredientListResponse> Ingredients { get; } = [];

    #region load
    [RelayCommand]
    private Task LoadAsync() => RunSafelyAsync(async () =>
    {
        var items = await service.GetListAsync();
        Ingredients.Clear();
        foreach (var item in items)
            Ingredients.Add(item);
    });
    #endregion
}
