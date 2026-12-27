using System.Globalization;
using System.Runtime.InteropServices;
using Lecture11.Portable;

namespace Lecture11.Tests;

// What behaves differently on another system. The tests pass on Windows, Linux and macOS.
public class DifferentSystems : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("lecture11-").FullName;

    [Fact]
    public void A_path_with_a_backslash_is_a_name_on_Linux()
    {
        #region path
        var wrong = "images\\soup.jpg";
        var right = Path.Combine("images", "soup.jpg");
        #endregion

        Assert.Equal(OperatingSystem.IsWindows() ? "soup.jpg" : "images\\soup.jpg", Path.GetFileName(wrong));
        Assert.Equal("soup.jpg", Path.GetFileName(right));
    }

    [Fact]
    public void The_case_of_letters_matters_on_Linux()
    {
        File.WriteAllText(Path.Combine(_folder, "Soup.jpg"), "");

        var found = File.Exists(Path.Combine(_folder, "soup.jpg"));

        Assert.Equal(!OperatingSystem.IsLinux(), found);
    }

    [Fact]
    public void A_number_depends_on_the_culture()
    {
        CultureInfo.CurrentCulture = new CultureInfo("cs-CZ");

        #region culture
        var text = 1.5.ToString();                                  // "1,5" in Czech
        var data = 1.5.ToString(CultureInfo.InvariantCulture);      // "1.5" everywhere

        var parsed = double.TryParse("1.5", out _);                 // false in Czech
        #endregion

        Assert.Equal("1,5", text);
        Assert.Equal("1.5", data);
        Assert.False(parsed);
    }

    [Fact]
    public void The_end_of_a_line_depends_on_the_system()
    {
        #region lines
        var fromWindows = "soup\r\ncake";

        var wrong = fromWindows.Split(Environment.NewLine);     // on Linux "soup\r" and "cake"
        var right = fromWindows.ReplaceLineEndings("\n").Split('\n');
        #endregion

        Assert.Equal([OperatingSystem.IsWindows() ? "soup" : "soup\r", "cake"], wrong);
        Assert.Equal(["soup", "cake"], right);
    }

    [Fact]
    public void The_name_of_a_time_zone_works_everywhere()
    {
        #region zone
        var utc = new DateTimeOffset(2027, 4, 26, 15, 0, 0, TimeSpan.Zero);
        var prague = TimeZoneInfo.FindSystemTimeZoneById("Europe/Prague");

        var lecture = TimeZoneInfo.ConvertTime(utc, prague);        // 17:00
        #endregion

        Assert.Equal(17, lecture.Hour);
    }

    [Fact]
    public void The_folder_of_the_source_code_is_known_only_on_the_computer_of_the_author()
    {
        Assert.EndsWith("Portable", DatabaseFolder.NextToSource(Path.Combine("home", "Portable", "DatabaseFolder.cs")));
        Assert.True(Directory.Exists(DatabaseFolder.OfUser()));
    }

    [Fact]
    public void The_test_uses_the_library_built_for_new_NET()
    {
        Assert.Equal(".NET", RecipeName.BuiltFor);
        Assert.True(RecipeName.IsValid("Soup"));
        Assert.False(RecipeName.IsValid("<Soup>"));
    }

    [Fact]
    public void The_program_knows_where_it_runs()
    {
        #region info
        var system = RuntimeInformation.OSDescription;              // Debian GNU/Linux 13 (trixie)
        var processor = RuntimeInformation.ProcessArchitecture;     // X64
        var runtime = RuntimeInformation.FrameworkDescription;      // .NET 11.0.0
        var identifier = RuntimeInformation.RuntimeIdentifier;      // linux-x64
        #endregion

        Assert.StartsWith(".NET 11", runtime);
        Assert.EndsWith(processor.ToString().ToLowerInvariant(), identifier);
        Assert.NotEmpty(system);
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
