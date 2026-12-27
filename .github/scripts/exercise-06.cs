#:property TargetFramework=net11.0-windows
#:property UseWindowsForms=true
#:property EnableWindowsTargeting=true
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

// Starts the finished application of exercise 6 on Windows and saves the pictures for its README.
// It runs in .github/workflows/screenshots.yml.
//
//   dotnet run .github/scripts/exercise-06.cs -- <path to the exe> <output folder>

using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Application = FlaUI.Core.Application;

if (args is not [var exe, var output])
{
    Console.Error.WriteLine("Usage: dotnet run .github/scripts/exercise-06.cs -- <path to the exe> <output folder>");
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
    window.Patterns.Transform.PatternOrDefault?.Resize(800, 700);
    window.SetForeground();

    Find("Lemonade");
    Save("list");

    Edits()[0].Text = "lemon";
    Edits()[1].Text = "30";
    Click("Search");
    Find("Found: 1");
    Save("filter");

    Edits()[1].Text = "soon";
    Click("Search");
    Find("Write a whole number of minutes.");
    Save("filter-error");
    Edits()[0].Text = "";
    Edits()[1].Text = "";
    Click("Search");
    Find("Found: 5");

    Click("New recipe");
    Find("Save");
    Edits()[0].Text = "a";
    Click("Save");
    Find("Recipe name must have at least 3 characters.");
    Save("form-errors");

    Edits()[0].Text = "Sweet lemonade";
    Edits()[1].Text = "15";
    Click("Save");
    Find("Recipe must contain at least 1 ingredient.");
    Save("form-domain-error");

    AddEntry("Lemon", "2", "Pieces");
    AddEntry("Sugar", "50", "G");
    Save("form");

    // The new recipe is in the list without any refresh.
    Click("Save");
    Find("Found: 6");
    Find("Sweet lemonade");
    Save("list-after");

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

// Text fields on the visible page from the top.
FlaUI.Core.AutomationElements.TextBox[] Edits()
    => [.. window!.FindAllDescendants(x => x.ByControlType(ControlType.Edit))
        .Where(x => !x.IsOffscreen)
        .OrderBy(x => x.BoundingRectangle.Y).ThenBy(x => x.BoundingRectangle.X)
        .Select(x => x.AsTextBox())];

void AddEntry(string ingredient, string amount, string unit)
{
    Choose(0, ingredient);
    Edits()[2].Text = amount;
    Choose(1, unit);
    Click("Add");
}

void Choose(int index, string item)
{
    var box = window!.FindAllDescendants(x => x.ByControlType(ControlType.ComboBox))
        .Where(x => !x.IsOffscreen)
        .OrderBy(x => x.BoundingRectangle.X)
        .ElementAt(index).AsComboBox();
    box.Expand();
    Thread.Sleep(TimeSpan.FromSeconds(1));
    box.Select(item);
    box.Collapse();
}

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
