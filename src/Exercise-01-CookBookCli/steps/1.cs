string command = args.Length > 0 ? args[0] : "help";

switch (command)
{
    case "list":
        Console.WriteLine("All recipes");
        break;
    default:
        Console.WriteLine("Commands: list, find <text>, show <number>");
        break;
}
