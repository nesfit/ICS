#:property TargetFramework=net11.0-windows
#:property UseWindowsForms=true
#:property EnableWindowsTargeting=true
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

// Starts the sample application of lecture 10 on Windows and saves the pictures used on its slides:
// a window that waits with await and the same window blocked by Result.
// It runs in .github/workflows/screenshots.yml.
//
//   dotnet run Lectures/Lecture_10/assets/screenshots.cs -- <path to the exe> <output folder>

using System.Drawing;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Application = FlaUI.Core.Application;

if (args is not [var exe, var output])
{
    Console.Error.WriteLine("Usage: dotnet run Lectures/Lecture_10/assets/screenshots.cs -- <path to the exe> <output folder>");
    return 2;
}

Directory.CreateDirectory(output);

using var automation = new UIA3Automation();
using var app = Application.Launch(exe);

try
{
    var window = app.GetMainWindow(automation, TimeSpan.FromSeconds(90))
        ?? throw new InvalidOperationException("The application did not open a window.");
    window.Patterns.Transform.PatternOrDefault?.Move(0, 0);
    window.Patterns.Transform.PatternOrDefault?.Resize(560, 420);
    window.SetForeground();

    // A blocked window does not answer questions, so everything has to be known before.
    var waiting = Center("Download: await");
    var blocking = Center("Download: Result");
    var area = window.BoundingRectangle;

    Mouse.Click(waiting);
    Thread.Sleep(1000);
    Save("window-await");
    Thread.Sleep(4000);
    Save("window-downloaded");

    Mouse.Click(blocking);
    Thread.Sleep(1000);
    Save("window-result-1");
    // The download takes three seconds. After eleven the clock still shows the time of the click.
    Mouse.Click(waiting);
    Thread.Sleep(8000);
    Mouse.Click(waiting);
    Thread.Sleep(2000);
    Save("window-result-2");

    return 0;

    Point Center(string name)
    {
        var bounds = Retry.WhileNull(
            () => window.FindAllDescendants(x => x.ByName(name)).FirstOrDefault(x => !x.IsOffscreen),
            timeout: TimeSpan.FromSeconds(20)).Result?.BoundingRectangle
            ?? throw new InvalidOperationException($"'{name}' is not on the screen.");
        return new Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
    }

    void Save(string name)
    {
        using var image = Capture.Rectangle(area);
        image.ToFile(Path.Combine(output, $"{name}.png"));
        Console.WriteLine($"{name}: {image.Bitmap.Width}×{image.Bitmap.Height}");
    }
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    using var screen = Capture.Screen();
    screen.ToFile(Path.Combine(output, "error.png"));
    return 1;
}
finally
{
    if (!app.HasExited)
        app.Kill();
}
