using CookBook.Application;
using CookBook.Infrastructure;
using CookBook.Infrastructure.Repositories;
using Lecture09.Application;
using Lecture09.Recipes;
using Lecture09.Services;
using Lecture09.Settings;
using Microsoft.EntityFrameworkCore;

namespace Lecture09;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // The sample starts with the same data every time.
        var file = Path.Combine(Path.GetTempPath(), "ics-lecture-09.db");
        AddServices(builder.Services, $"Data Source={file}");

        #region validate
#if DEBUG
        builder.ConfigureContainer(new DefaultServiceProviderFactory(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }));
#endif
        #endregion

        var app = builder.Build();

        #region migrate
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<CookBookDbContext>();
            dbContext.Database.EnsureDeleted();
            dbContext.Database.Migrate();
            SampleData.Add(dbContext);
        }
        #endregion

        return app;
    }

    public static void AddServices(IServiceCollection services, string connectionString)
    {
        #region scoped
        services.AddDbContext<CookBookDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IRecipeRepository, EfRecipeRepository>();
        services.AddScoped<RecipeService>();
        services.AddScoped<IngredientService>();
        #endregion

        #region singleton
        services.AddSingleton<AppShell>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<CurrentUser>();
        services.AddSingleton(typeof(ServiceRunner<>));
        #endregion

        services.AddTransient<RecipeListPage>();
        services.AddTransient<RecipeListViewModel>();
        services.AddTransient<RecipeFormPage>();
        services.AddTransient<RecipeFormViewModel>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<SettingsViewModel>();
    }
}
