#:property TargetFramework=net11.0-windows
#:property UseWindowsForms=true
#:property EnableWindowsTargeting=true
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

// Starts the sample application of lecture 9 on Windows and saves the pictures used on its slides.
// It runs in .github/workflows/screenshots.yml.
//
//   dotnet run Lectures/Lecture_09/assets/screenshots.cs -- <path to the exe> <output folder>

using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Application = FlaUI.Core.Application;

if (args is not [var exe, var output])
{
    Console.Error.WriteLine("Usage: dotnet run Lectures/Lecture_09/assets/screenshots.cs -- <path to the exe> <output folder>");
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
    window.Patterns.Transform.PatternOrDefault?.Resize(640, 520);
    window.SetForeground();

    Find("Lemonade");
    Save("list-light");

    Click("Ice cubes");
    Find("Save");
    Save("form-light");

    // A recipe without ingredients is refused by the domain, an empty name by the form.
    Click("Remove");
    Click("Save");
    Save("form-refused");
    var name = window.FindFirstDescendant(x => x.ByControlType(ControlType.Edit)).AsTextBox();
    name.Text = "X";
    Click("Save");
    Save("form-error");
    ClickBack();

    Click("Traps");
    Find("Change the color");
    Save("traps-light");
    Click("Change the color");
    Save("traps-changed");

    Click("Settings");
    Find("Dark theme");
    Save("settings-light");
    Toggle();
    Save("settings-dark");
    Click("Traps");
    Save("traps-dark");
    Click("Recipes");
    Find("Lemonade");
    Save("list-dark");

    Click("Settings");
    ChooseLanguage("cs");
    Find("Tmavý režim");
    Save("settings-czech");
    Click("Recepty");
    Click("Ice cubes");
    Find("Uložit");
    Save("form-dark-czech");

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

void Toggle()
    => window!.FindFirstDescendant(x => x.ByControlType(ControlType.Button).And(new FlaUI.Core.Conditions.PropertyCondition(automation.PropertyLibrary.PatternAvailability.IsTogglePatternAvailable, true)))
        .Patterns.Toggle.Pattern.Toggle();

void ChooseLanguage(string language)
{
    var box = window!.FindFirstDescendant(x => x.ByControlType(ControlType.ComboBox)).AsComboBox();
    box.Expand();
    Click(language);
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
