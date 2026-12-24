#:package Microsoft.CodeAnalysis.CSharp@4.14.0
#:property PublishAot=false
#:property JsonSerializerIsReflectionEnabledByDefault=true

// Keeps the code on the slides consistent with CookBook and the highlighted lines meaningful.
// The rules are described in Lectures/README.md. Run from the root of the repository:
//
//   dotnet run Lectures/_snippets/snippets.cs -- check [--cookbook <clone>]    nothing has changed since the last review
//   dotnet run Lectures/_snippets/snippets.cs -- update --cookbook <clone>     loads the snippets from the pinned commit
//   dotnet run Lectures/_snippets/snippets.cs -- accept                        confirms the reviewed slides

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

const string folder = "Lectures/_snippets";
const string sourcesPath = $"{folder}/sources.json";
const string lockPath = $"{folder}/lock.json";
const int maxLineLength = 106; // longer lines do not fit on a slide

var json = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true,
    NewLine = "\n",
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

if (!File.Exists(sourcesPath))
    return Fail("Run this from the root of the repository.");

var command = args.FirstOrDefault();
var clone = args is [_, "--cookbook", var path] ? path : null;
if (command is not ("check" or "update" or "accept") || (args.Length > 1 && clone is null) || (command == "update" && clone is null))
    return Fail("Usage: check [--cookbook <clone>] | update --cookbook <clone> | accept");

var errors = new List<string>();
var sources = JsonSerializer.Deserialize<Sources>(File.ReadAllText(sourcesPath), json)!;
var saved = File.Exists(lockPath)
    ? JsonSerializer.Deserialize<Lock>(File.ReadAllText(lockPath), json)!
    : new Lock(sources.Repository, "", false, [], [], []);

if (command == "update")
{
    var imports = Load(sources.Imports);
    var shortened = Load(sources.Shortened);
    if (errors.Count > 0)
        return Report();

    foreach (var (name, snippet) in imports)
    {
        var file = $"{folder}/{name}";
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, snippet.Code + "\n");
    }

    foreach (var name in saved.Imports.Keys.Except(imports.Keys))
        File.Delete($"{folder}/{name}");

    // The previous hash of a shortened code stays, so `check` fails until someone reviews the slide.
    var locked = saved with
    {
        Repository = sources.Repository,
        Commit = sources.Commit,
        LinkToSource = sources.LinkToSource,
        Imports = Order(imports.ToDictionary(x => x.Key, x => x.Value.ToEntry())),
        Shortened = Order(shortened.ToDictionary(x => x.Key, x => x.Value.ToEntry() with
        {
            Reviewed = saved.Shortened.GetValueOrDefault(x.Key)?.Reviewed,
        })),
    };
    Save(locked);
    Console.WriteLine($"Loaded {imports.Count + shortened.Count} snippets from {sources.Commit[..8]}.");
    ReportChanges(locked);
    return 0;
}

var uses = FindUses();

if (command == "accept")
{
    if (errors.Count > 0)
        return Report();

    ReportChanges(saved);
    Save(saved with
    {
        Uses = uses,
        Shortened = Order(saved.Shortened.ToDictionary(x => x.Key, x => x.Value with { Reviewed = x.Value.Sha256 })),
    });
    Console.WriteLine("Accepted. Commit lock.json together with the slides.");
    return 0;
}

CheckLock();
if (clone is not null)
    CheckCookBook();

return Report();

void CheckLock()
{
    if (saved.Commit != sources.Commit || saved.Repository != sources.Repository || saved.LinkToSource != sources.LinkToSource
        || !SameSources(saved.Imports, sources.Imports) || !SameSources(saved.Shortened, sources.Shortened))
        errors.Add("sources.json has changed, run `update`.");

    foreach (var (name, entry) in saved.Imports)
    {
        var file = $"{folder}/{name}";
        if (!File.Exists(file))
            errors.Add($"{name}: the file is missing, run `update`.");
        else if (Hash(ReadText(file).TrimEnd('\n')) != entry.Sha256)
            errors.Add($"{name}: the copy was edited by hand. Change the code in CookBook and run `update`.");
    }

    foreach (var difference in Differences(saved))
        errors.Add(difference);
}

void CheckCookBook()
{
    foreach (var (name, snippet) in Load(sources.Imports).Concat(Load(sources.Shortened)))
        if ((saved.Imports.GetValueOrDefault(name) ?? saved.Shortened.GetValueOrDefault(name))?.Sha256 != Hash(snippet.Code))
            errors.Add($"{name}: differs from CookBook at {sources.Commit[..8]}, run `update`.");
}

void ReportChanges(Lock current)
{
    foreach (var difference in Differences(current))
        Console.WriteLine($"review: {difference}");
}

// Everything on the slides that differs from the state somebody has reviewed.
IEnumerable<string> Differences(Lock current)
{
    foreach (var (name, entry) in current.Shortened)
        if (entry.Reviewed != entry.Sha256)
            yield return $"{name}: the original of a hand-shortened code has changed ({entry.Path}:{entry.StartLine}).";

    var actual = FindUses();
    foreach (var use in actual)
    {
        var before = current.Uses.FirstOrDefault(x => x.Deck == use.Deck && x.Slide == use.Slide && x.Code == use.Code);
        if (before is null)
            yield return $"{use.Deck}, slide \"{use.Slide}\": new or renamed code {use.Code}.";
        else if (before.Sha256 != use.Sha256)
            yield return $"{use.Deck}, slide \"{use.Slide}\": {use.Code} has changed, check the highlighted lines and the text.";
        else if (!before.Steps.Select(x => string.Join('\n', x)).SequenceEqual(use.Steps.Select(x => string.Join('\n', x))))
            yield return $"{use.Deck}, slide \"{use.Slide}\": different lines of {use.Code} are highlighted.";
    }

    foreach (var use in current.Uses.Where(x => !actual.Any(y => x.Deck == y.Deck && x.Slide == y.Slide && x.Code == y.Code)))
        yield return $"{use.Deck}, slide \"{use.Slide}\": {use.Code} is not there any more.";
}

List<Use> FindUses()
{
    errors.Clear();
    var result = new List<Use>();
    var usedNames = new HashSet<string>();

    foreach (var deck in Directory.GetFiles("Lectures", "slides.md", SearchOption.AllDirectories).Select(x => x.Replace('\\', '/')).Order(StringComparer.Ordinal))
    {
        var lines = ReadText(deck).Split('\n');
        var slide = "";
        var inlineNumber = 0;

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];

            if (line.StartsWith("# "))
            {
                slide = line[2..].Trim();
                inlineNumber = 0;
            }

            foreach (Match match in Regex.Matches(line, "<CodeSource name=\"([^\"]+)\""))
            {
                var name = match.Groups[1].Value;
                usedNames.Add(name);
                if (!sources.Imports.ContainsKey(name) && !sources.Shortened.ContainsKey(name))
                    errors.Add($"{deck}:{i + 1}: {name} is not in sources.json.");
            }

            var import = Regex.Match(line, @"^\s*<<<\s*(?<file>[^\s#{]+)(#(?<region>[\w-]+))?(?<options>.*)$");
            if (import.Success)
            {
                var file = Path.GetRelativePath(".", Path.Combine(Path.GetDirectoryName(deck)!, import.Groups["file"].Value)).Replace('\\', '/');
                if (!File.Exists(file))
                {
                    errors.Add($"{deck}:{i + 1}: {file} does not exist.");
                    continue;
                }

                if (file.StartsWith(folder + "/"))
                    usedNames.Add(file[(folder.Length + 1)..]);

                var code = ReadText(file).TrimEnd('\n');
                var region = import.Groups["region"].Value;
                if (region != "")
                {
                    // Slidev shows the whole file when the region does not exist.
                    var part = GetRegion(code, region);
                    if (part is null)
                    {
                        errors.Add($"{deck}:{i + 1}: {file} has no region {region}.");
                        continue;
                    }

                    code = part;
                    file += $"#{region}";
                }

                Add(file, code, import.Groups["options"].Value, i);
                continue;
            }

            var fence = Regex.Match(line, @"^\s*```(?<language>[\w#+-]+)(?<options>.*)$");
            if (fence.Success)
            {
                var start = i++;
                var code = new List<string>();
                while (i < lines.Length && lines[i].Trim() != "```")
                    code.Add(lines[i++]);

                if (fence.Groups["language"].Value is not ("text" or "mermaid"))
                    Add($"inline {++inlineNumber}", string.Join('\n', code), fence.Groups["options"].Value, start);
            }

            void Add(string name, string code, string options, int lineIndex)
            {
                var codeLines = code.Split('\n');
                var place = $"{deck}:{lineIndex + 1}: {name}";

                for (var n = 0; n < codeLines.Length; n++)
                    if (codeLines[n].Length > maxLineLength)
                        errors.Add($"{place}: line {n + 1} has {codeLines[n].Length} characters, at most {maxLineLength} fit.");

                var steps = new List<List<string>>();
                var range = Regex.Match(options, @"\{(?<steps>[\d,\-|*\s]+|(all|none|hide|\*|[\d,\-|\s])+)\}").Groups["steps"].Value;
                foreach (var step in range.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (step is "all" or "*" or "none" or "hide")
                    {
                        steps.Add([step]);
                        continue;
                    }

                    var numbers = step.Split(',').SelectMany(part =>
                    {
                        var limits = part.Split('-').Select(int.Parse).ToArray();
                        return Enumerable.Range(limits[0], limits[^1] - limits[0] + 1);
                    }).ToList();

                    if (numbers.Count == 0 || numbers.Any(n => n < 1 || n > codeLines.Length))
                    {
                        errors.Add($"{place}: step {step} is outside of the code, which has {codeLines.Length} lines.");
                        continue;
                    }

                    if (numbers.All(n => codeLines[n - 1].Trim().Trim('{', '}', '(', ')', ';') == ""))
                        errors.Add($"{place}: step {step} highlights only empty lines or brackets.");

                    steps.Add(numbers.Select(n => $"{n}: {codeLines[n - 1].Trim()}").ToList());
                }

                // Code written directly on the slide matters only when some of its lines are highlighted.
                if (!name.StartsWith("inline") || steps.Count > 0)
                    result.Add(new Use(deck, slide, name, Hash(code), steps));
            }
        }
    }

    foreach (var name in sources.Imports.Keys.Concat(sources.Shortened.Keys).Except(usedNames))
        errors.Add($"sources.json: {name} is not used on any slide.");

    return result;
}

Dictionary<string, Snippet> Load(Dictionary<string, string> definitions)
{
    var result = new Dictionary<string, Snippet>();
    foreach (var (name, source) in definitions)
    {
        var (file, members) = source.Split('#') is [var f, var m] ? (f, m.Split(',')) : (source, []);
        var text = Git("show", $"{sources.Commit}:{file}");
        if (text is null)
        {
            errors.Add($"{name}: {file} does not exist at {sources.Commit}. Is the clone up to date?");
            continue;
        }

        text = Normalize(text);
        if (members.Length == 0)
        {
            result[name] = new Snippet(source, file, 1, text.TrimEnd('\n').Count(x => x == '\n') + 1, text.TrimEnd('\n'));
            continue;
        }

        var root = CSharpSyntaxTree.ParseText(text).GetRoot();
        var parts = new List<(int Start, int End, string Code)>();
        foreach (var member in members)
        {
            var found = root.DescendantNodes().OfType<MemberDeclarationSyntax>().Where(x => GetName(x) == member).ToList();
            if (found.Count != 1)
            {
                errors.Add($"{name}: {member} was found {found.Count} times in {file}.");
                continue;
            }

            var span = found[0].GetLocation().GetLineSpan();
            var (first, last) = (span.StartLinePosition.Line, span.EndLinePosition.Line);
            parts.Add((first + 1, last + 1, Dedent(text.Split('\n')[first..(last + 1)])));
        }

        if (parts.Count == members.Length)
            result[name] = new Snippet(source, file, parts.Min(x => x.Start), parts.Max(x => x.End), Join(parts.Select(x => x.Code)));
    }

    return result;
}

// One-line members stay together, longer ones are separated by an empty line.
static string Join(IEnumerable<string> members)
    => members.Aggregate((all, next) => all + (all.Split('\n')[^1].StartsWith('}') || next.Contains('\n') ? "\n\n" : "\n") + next);

// Recipe.Create, Recipe._ingredients, Recipe..ctor or only Recipe for the whole type.
static string? GetName(MemberDeclarationSyntax member)
{
    var type = (member.Parent as BaseTypeDeclarationSyntax)?.Identifier.Text;
    var name = member switch
    {
        BaseTypeDeclarationSyntax x => x.Identifier.Text,
        MethodDeclarationSyntax x => x.Identifier.Text,
        PropertyDeclarationSyntax x => x.Identifier.Text,
        ConstructorDeclarationSyntax => ".ctor",
        FieldDeclarationSyntax x => x.Declaration.Variables[0].Identifier.Text,
        _ => null,
    };
    return name is null || type is null ? name : $"{type}.{name}";
}

static string? GetRegion(string code, string name)
{
    var lines = code.Split('\n');
    var start = Array.FindIndex(lines, x => Regex.IsMatch(x, $@"^\s*(#|//\s*#?|<!--\s*#?)\s*region\s+{Regex.Escape(name)}\s*(-->)?\s*$"));
    var end = start < 0 ? -1 : Array.FindIndex(lines, start, x => Regex.IsMatch(x, @"^\s*(#|//\s*#?|<!--\s*#?)\s*endregion\b"));
    return end < 0 ? null : Dedent(lines[(start + 1)..end]);
}

static string Dedent(string[] lines)
{
    var indent = lines.Where(x => x.Trim() != "").Select(x => x.Length - x.TrimStart().Length).DefaultIfEmpty(0).Min();
    return string.Join('\n', lines.Select(x => x.Trim() == "" ? "" : x[indent..].TrimEnd()));
}

string? Git(params string[] arguments)
{
    var start = new ProcessStartInfo("git", ["-C", clone!, .. arguments])
    {
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        StandardOutputEncoding = Encoding.UTF8,
    };
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    error.Wait();
    return process.ExitCode == 0 ? output : null;
}

int Report()
{
    foreach (var error in errors)
        Console.Error.WriteLine(error);

    Console.WriteLine(errors.Count == 0 ? "The code on the slides is consistent." : $"{errors.Count} problems, see Lectures/README.md.");
    return errors.Count == 0 ? 0 : 1;
}

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 2;
}

void Save(Lock value) => File.WriteAllText(lockPath, JsonSerializer.Serialize(value, json) + "\n");

static bool SameSources(Dictionary<string, Entry> entries, Dictionary<string, string> definitions)
    => entries.Count == definitions.Count && entries.All(x => definitions.GetValueOrDefault(x.Key) == x.Value.Source);

static Dictionary<string, T> Order<T>(Dictionary<string, T> values)
    => values.OrderBy(x => x.Key, StringComparer.Ordinal).ToDictionary();

static string ReadText(string file) => Normalize(File.ReadAllText(file));

static string Normalize(string text) => text.TrimStart('\uFEFF').ReplaceLineEndings("\n");

static string Hash(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

record Sources(string Repository, string Commit, bool LinkToSource, Dictionary<string, string> Imports, Dictionary<string, string> Shortened);

record Lock(string Repository, string Commit, bool LinkToSource, Dictionary<string, Entry> Imports, Dictionary<string, Entry> Shortened, List<Use> Uses);

record Entry(string Source, string Path, int StartLine, int EndLine, string Sha256, string? Reviewed = null);

record Use(string Deck, string Slide, string Code, string Sha256, List<List<string>> Steps);

record Snippet(string Source, string Path, int StartLine, int EndLine, string Code)
{
    public Entry ToEntry() => new(Source, Path, StartLine, EndLine, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Code))));
}
