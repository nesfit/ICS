using CookBook.Application;
using CookBook.Application.Ingredients;
using CookBook.Application.Recipes;
using CookBook.Infrastructure;
using CookBook.Infrastructure.Repositories;
using CookBook.Presentation.Recipes;
using CookBook.Presentation.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CookBook.Presentation;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // The folder for data of this application. The folder of the program may be read-only.
        var file = Path.Combine(FileSystem.AppDataDirectory, "cookbook-07.db");
        AddServices(builder.Services, $"Data Source={file}");

#if DEBUG
        // Messages of the logger are in the window Output.
        builder.Logging.AddDebug();
        builder.ConfigureContainer(new DefaultServiceProviderFactory(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }));
#endif

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<CookBookDbContext>();
            dbContext.Database.Migrate();
            SampleData.AddToEmptyDatabase(dbContext);
        }

        return app;
    }

    public static void AddServices(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CookBookDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ICookBookDbContext>(provider => provider.GetRequiredService<CookBookDbContext>());
        services.AddScoped<IRecipeRepository, EfRecipeRepository>();
        services.AddScoped<IIngredientRepository, EfIngredientRepository>();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<RecipeService>();
        services.AddScoped<IngredientService>();

        services.AddSingleton<AppShell>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton(typeof(ServiceRunner<>));

        services.AddTransient<RecipeListPage>();
        services.AddTransient<RecipeListViewModel>();
        services.AddTransient<RecipeFormPage>();
        services.AddTransient<RecipeFormViewModel>();
        services.AddTransient<RecipeDetailPage>();
        services.AddTransient<RecipeDetailViewModel>();
    }
}
