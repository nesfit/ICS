// Puts the solution into the state after the given step. It overwrites your changes in the files of the exercise.
//
//   dotnet run steps/apply.cs -- 3      the code after step 3
//   dotnet run steps/apply.cs -- 0      the beginning

string steps = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
string root = Path.GetDirectoryName(steps)!;

if (args.Length != 1 || !int.TryParse(args[0], out int wanted) || wanted is < 0 or > 5)
{
    Console.WriteLine("Usage: dotnet run steps/apply.cs -- <0-5>");
    return 1;
}

// Files of all steps. The newest version up to the wanted step is used, files of later steps are removed.
var files = Directory.GetDirectories(steps)
    .SelectMany(step => Directory.GetFiles(step, "*.cs", SearchOption.AllDirectories)
        .Select(source => (Step: int.Parse(Path.GetFileName(step)), Source: source, Path: Path.GetRelativePath(step, source))))
    .GroupBy(file => file.Path);

// Migrations created during the exercise have other names than ours, so the folder starts empty. The database belongs to them.
string infrastructure = Path.Combine(root, "CookBook.Infrastructure");
string migrations = Path.Combine(infrastructure, "Migrations");
if (Directory.Exists(migrations))
    Directory.Delete(migrations, recursive: true);
foreach (string database in Directory.Exists(infrastructure) ? Directory.GetFiles(infrastructure, "cookbook.db*") : [])
    File.Delete(database);

foreach (var file in files)
{
    string target = Path.Combine(root, file.Key);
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
