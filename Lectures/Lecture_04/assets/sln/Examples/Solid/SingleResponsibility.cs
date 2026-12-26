namespace Examples.Solid;

#region manager
public class RecipeManager
{
    public void Save(string name, int minutes)
    {
        if (name.Length < 3 || minutes <= 0)
        {
            Console.WriteLine("Error: check the name and the time.");
            return;
        }

        File.AppendAllText("recipes.csv", $"{name};{minutes}\n");
        Console.WriteLine($"Saved: {name}");
    }
}
#endregion
