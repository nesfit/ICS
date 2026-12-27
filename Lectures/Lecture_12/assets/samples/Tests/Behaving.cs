using Lecture12.Patterns;
using Action = Lecture12.Patterns.Action;

namespace Lecture12.Tests;

public class Behaving
{
    private readonly Recipe _soup = new("Soup", 30, ["water"]);

    [Fact]
    public void Strategy_is_chosen_while_the_program_runs()
    {
        #region strategy-use
        Dictionary<string, IRecipeExporter> exporters = new()
        {
            [".txt"] = new TextExporter(),
            [".md"] = new MarkdownExporter()
        };

        var text = exporters[Path.GetExtension("soup.md")].Export(_soup);
        #endregion

        Assert.Equal("# Soup", text);
    }

    [Fact]
    public void Strategy_can_be_a_function()
    {
        Recipe[] recipes = [new("Soup", 30, []), new("Lemonade", 5, [])];

        #region strategy-lambda
        Func<Recipe, string> exporter = recipe => $"* {recipe.Name}";

        var fastest = recipes.MinBy(recipe => recipe.Minutes);
        var byName = recipes.OrderBy(recipe => recipe.Name);
        #endregion

        Assert.Equal("* Soup", exporter(_soup));
        Assert.Equal("Lemonade", fastest!.Name);
        Assert.Equal("Lemonade", byName.First().Name);
    }

    [Fact]
    public void State_decides_what_is_possible()
    {
        var order = new Order();
        order.Next();

        Assert.IsType<Cooking>(order.State);
        Assert.Throws<InvalidOperationException>(order.Cancel);
    }

    [Fact]
    public void A_table_of_states_does_the_same()
    {
        Assert.Equal(Status.Cooking, Status.Waiting.After(Action.Next));
        Assert.Throws<InvalidOperationException>(() => Status.Cooking.After(Action.Cancel));
    }

    [Fact]
    public void A_command_can_be_undone()
    {
        #region undo
        List<string> ingredients = ["water"];
        var history = new History();

        history.Run(new AddIngredient(ingredients, "lemon"));
        history.Run(new AddIngredient(ingredients, "salt"));
        history.Undo();                                  // water, lemon
        #endregion

        Assert.Equal(["water", "lemon"], ingredients);
    }

    [Fact]
    public void Everyone_in_a_chain_calls_the_next_one()
    {
        List<string> log = [];

        #region pipeline-use
        Behavior logging = (order, next) =>
        {
            log.Add("before");
            var result = next(order);
            log.Add("after");
            return result;
        };
        Behavior checking = (order, next) => order == "" ? "Nothing to cook" : next(order);

        var kitchen = Pipeline.Build(order => $"{order} is ready", logging, checking);
        #endregion

        Assert.Equal("Soup is ready", kitchen("Soup"));
        Assert.Equal("Nothing to cook", kitchen(""));
        Assert.Equal(["before", "after", "before", "after"], log);
    }

    [Fact]
    public void An_event_keeps_the_subscriber_alive()
    {
        var timer = new KitchenTimer();
        var subscriber = Subscribe(timer);
        GC.Collect();
        Assert.True(subscriber.IsAlive);
        GC.KeepAlive(timer);
    }

    [Fact]
    public void Null_object_does_nothing()
    {
        Assert.Equal(2, new RecipeImport().Run(["Soup", "Cake"]));
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static WeakReference Subscribe(KitchenTimer timer)
    {
        var window = new Window();
        timer.Finished += window.Show;
        return new WeakReference(window);
    }

    private class KitchenTimer
    {
        public event System.Action? Finished;
        public void Finish() => Finished?.Invoke();
    }

    private class Window { public void Show() { } }
}
