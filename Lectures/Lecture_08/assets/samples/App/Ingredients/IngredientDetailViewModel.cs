using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lecture08.Application;

namespace Lecture08.Ingredients;

#region query
public partial class IngredientDetailViewModel(IngredientService service, INavigationService navigation)
    : ObservableObject, IQueryAttributable
{
    private Guid _id;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Id", out var value) && value is Guid id)
            _id = id;
    }

    #endregion

    #region load
    [ObservableProperty]
    public partial IngredientDetailResponse? Ingredient { get; set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public async Task OnAppearingAsync()
    {
        var result = await service.GetDetailAsync(_id);
        Ingredient = result.IsSuccess ? result.Value : null;
        ErrorMessage = result.IsFailure ? result.Error.Message : null;
    }
    #endregion

    [RelayCommand]
    private Task EditAsync() => navigation.GoToAsync("/edit", new Dictionary<string, object> { ["Id"] = _id });

    [RelayCommand]
    private Task GoBackAsync() => navigation.GoBackAsync();
}
