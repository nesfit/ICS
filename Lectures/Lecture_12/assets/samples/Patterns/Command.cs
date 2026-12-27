namespace Lecture12.Patterns;

#region command
public interface IEdit
{
    void Do();
    void Undo();
}

public class AddIngredient(List<string> ingredients, string name) : IEdit
{
    public void Do() => ingredients.Add(name);
    public void Undo() => ingredients.RemoveAt(ingredients.Count - 1);
}
#endregion

#region history
public class History
{
    private readonly Stack<IEdit> _done = new();

    public void Run(IEdit edit)
    {
        edit.Do();
        _done.Push(edit);
    }

    public void Undo() { if (_done.TryPop(out var edit)) edit.Undo(); }
}
#endregion
