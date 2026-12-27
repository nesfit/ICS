using Lecture10.Import;

namespace Lecture10;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddTransient<ImportPage>();
        builder.Services.AddTransient<ImportViewModel>();
        builder.Services.AddSingleton<PictureService>(_ => new PictureService());

        return builder.Build();
    }
}
