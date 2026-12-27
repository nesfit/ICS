// Puts the solution into the state after the given step. It overwrites your changes in the files of the exercise.
//
//   dotnet run steps/apply.cs -- 3      the code after step 3
//   dotnet run steps/apply.cs -- 0      the beginning

string steps = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
string root = Path.GetDirectoryName(steps)!;

if (args.Length != 1 || !int.TryParse(args[0], out int wanted) || wanted is < 0 or > 4)
{
    Console.WriteLine("Usage: dotnet run steps/apply.cs -- <0-4>");
    return 1;
}

// Files of all steps. The newest version up to the wanted step is used, files of later steps are removed.
// Step 0 contains the original versions of files that the exercise changes.
var files = Directory.GetDirectories(steps)
    .SelectMany(step => Directory.GetFiles(step, "*", SearchOption.AllDirectories)
        .Select(source => (Step: int.Parse(Path.GetFileName(step)), Source: source, Path: Path.GetRelativePath(step, source))))
    .GroupBy(file => file.Path)
    .ToList();

// A migration created during the exercise has another name than ours. The database already knows it, so it stays instead of ours.
string migrations = Path.Combine(root, "CookBook.Infrastructure", "Migrations");
var known = files.Select(file => Path.Combine(root, file.Key)).ToHashSet();
var own = Directory.GetFiles(migrations, "*_RecipeCookings*.cs").Where(file => !known.Contains(file)).ToList();
if (wanted < 2)
{
    own.ForEach(File.Delete);
    own.Clear();
}

foreach (var file in files)
{
    string target = Path.Combine(root, file.Key);

    if (own.Count > 0 && file.Key.Contains("_RecipeCookings"))
        continue;

    string? source = file.Where(version => version.Step <= wanted).OrderBy(version => version.Step).LastOrDefault().Source;

    if (source is not null)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(source, target, overwrite: true);
        // A copy keeps the old time of the file and the build would skip it.
        File.SetLastWriteTimeUtc(target, DateTime.UtcNow);
    }
    else if (File.Exists(target))
    {
        File.Delete(target);
    }
}

Console.WriteLine($"The solution is in the state after step {wanted}.");
return 0;
