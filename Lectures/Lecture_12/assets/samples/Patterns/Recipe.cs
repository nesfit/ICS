namespace Lecture12.Patterns;

public record Recipe(string Name, int Minutes, IReadOnlyList<string> Ingredients);
