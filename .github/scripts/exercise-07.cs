#:property TargetFramework=net11.0-windows
#:property UseWindowsForms=true
#:property EnableWindowsTargeting=true
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

// Starts the finished application of exercise 7 on Windows and saves the pictures for its README.
// It runs in .github/workflows/screenshots.yml.
//
//   dotnet run .github/scripts/exercise-07.cs -- <path to the exe> <output folder>

using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Application = FlaUI.Core.Application;

if (args is not [var exe, var output])
{
    Console.Error.WriteLine("Usage: dotnet run .github/scripts/exercise-07.cs -- <path to the exe> <output folder>");
    return 2;
}

Directory.CreateDirectory(output);

using var automation = new UIA3Automation();
using var app = Application.Launch(exe);
Window? window = null;

try
{
    window = app.GetMainWindow(automation, TimeSpan.FromSeconds(90))
        ?? throw new InvalidOperationException("The application did not open a window.");
    window.Patterns.Transform.PatternOrDefault?.Move(0, 0);
    window.Patterns.Transform.PatternOrDefault?.Resize(800, 600);
    window.SetForeground();

    Click("Lemonade");
    Find("Not cooked yet.");
    Save("detail-empty");

    Click("Mark as cooked");
    Save("detail");

    Click("Mark as cooked");
    Find("The recipe is already marked as cooked on this day.");
    Save("detail-refused");

    // The page is new, so the history comes from the database.
    ClickBack();
    Click("Lemonade");
    Find("Mark as cooked");
    Save("detail-again");

    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    using (var screen = Capture.Screen())
        screen.ToFile(Path.Combine(output, "error.png"));
    if (window is not null)
        PrintTree(window, 0);
    return 1;
}
finally
{
    if (!app.HasExited)
        app.Kill();
}

AutomationElement Find(string name)
{
    var element = Retry.WhileNull(
        () => app.GetAllTopLevelWindows(automation)
            .SelectMany(top => top.FindAllDescendants(x => x.ByName(name)))
            .FirstOrDefault(x => !x.IsOffscreen),
        timeout: TimeSpan.FromSeconds(20)).Result;

    return element ?? throw new InvalidOperationException($"'{name}' is not on the screen.");
}

void Click(string name)
{
    var element = Find(name);
    Thread.Sleep(TimeSpan.FromSeconds(1));

    // A button can be pressed without the mouse, a click of the mouse is sometimes lost on the CI machine.
    if (element.Patterns.Invoke.TryGetPattern(out var invoke))
        invoke.Invoke();
    else
        ClickCenter(element);
}

// The arrow in the title of the page.
void ClickBack()
    => ClickCenter(window!.FindFirstDescendant(x => x.ByAutomationId("NavigationViewBackButton"))
        ?? throw new InvalidOperationException("The page has no button to go back."));

void ClickCenter(AutomationElement element)
{
    Thread.Sleep(TimeSpan.FromSeconds(1));
    var bounds = element.BoundingRectangle;
    Mouse.Click(new System.Drawing.Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2));
}

void Save(string name)
{
    // The change of the page is animated.
    Thread.Sleep(TimeSpan.FromSeconds(2));

    if (app.HasExited)
        throw new InvalidOperationException($"The application ended before the picture '{name}'.");

    using var image = Capture.Element(window!);
    image.ToFile(Path.Combine(output, $"{name}.png"));
    Console.WriteLine($"{name}: {image.Bitmap.Width}×{image.Bitmap.Height}");
}

static void PrintTree(AutomationElement element, int level)
{
    Console.Error.WriteLine($"{new string(' ', level * 2)}{element.Properties.ControlType.ValueOrDefault} '{element.Properties.Name.ValueOrDefault}' {element.Properties.BoundingRectangle.ValueOrDefault}");
    foreach (var child in element.FindAllChildren())
        PrintTree(child, level + 1);
}
