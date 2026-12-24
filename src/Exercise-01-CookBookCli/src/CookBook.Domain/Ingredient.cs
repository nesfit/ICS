namespace CookBook.Domain;

public class Ingredient
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }

    public Ingredient(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new CookBookException("Ingredient must have a name.");

        Name = name;
    }
}
