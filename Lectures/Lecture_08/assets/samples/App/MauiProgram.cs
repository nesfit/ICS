using CommunityToolkit.Mvvm.Messaging;
using Lecture08.Application;
using Lecture08.Ingredients;

namespace Lecture08;

#region program
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        AddServices(builder.Services);

        return builder.Build();
    }

    #endregion

    public static void AddServices(IServiceCollection services)
    {
        #region services
        services.AddSingleton<AppShell>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IMessenger>(new WeakReferenceMessenger());

        services.AddTransient<IngredientListPage>();
        services.AddTransient<IngredientListViewModel>();
        #endregion
        services.AddTransient<IngredientDetailPage>();
        services.AddTransient<IngredientDetailViewModel>();
        services.AddTransient<IngredientFormPage>();
        services.AddTransient<IngredientFormViewModel>();

        // The data are in memory, so there must be only one instance.
        services.AddSingleton<IngredientService>();
    }
}
