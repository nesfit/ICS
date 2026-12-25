// Puts the solution into the state after the given step. It overwrites your changes in the files of the exercise.
//
//   dotnet run steps/apply.cs -- 3      the code after step 3
//   dotnet run steps/apply.cs -- 0      the beginning

string steps = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
string root = Path.GetDirectoryName(steps)!;

if (args.Length != 1 || !int.TryParse(args[0], out int wanted) || !Directory.Exists(Path.Combine(steps, args[0])))
{
    Console.WriteLine("Usage: dotnet run steps/apply.cs -- <0-5>");
    return 1;
}

// Files of all steps. The newest version up to the wanted step is used, files of later steps are removed.
var files = Directory.GetDirectories(steps)
    .SelectMany(step => Directory.GetFiles(step, "*.cs", SearchOption.AllDirectories)
        .Select(source => (Step: int.Parse(Path.GetFileName(step)), Source: source, Path: Path.GetRelativePath(step, source))))
    .GroupBy(file => file.Path);

foreach (var file in files)
{
    string target = Path.Combine(root, file.Key);
    string? source = file.Where(version => version.Step <= wanted).OrderBy(version => version.Step).LastOrDefault().Source;

    if (source is null)
        File.Delete(target);
    else
        File.Copy(source, target, overwrite: true);
}

Console.WriteLine($"The solution is in the state after step {wanted}.");
return 0;
