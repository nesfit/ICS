// The name comes from the outside, for example from settings. No code uses the class TextExporter.
var name = args[0];

var type = Type.GetType(name);
if (type is null)
{
    Console.WriteLine($"{name} does not exist");
    return 1;
}

var exporter = (IExporter)Activator.CreateInstance(type)!;
Console.WriteLine(exporter.Export("Soup"));
return 0;

interface IExporter { string Export(string recipe); }

class TextExporter : IExporter { public string Export(string recipe) => $"* {recipe}"; }
