namespace Lecture12.Patterns.Visitor;

#region elements
public interface IVisitor
{
    void Visit(Work work);
    void Visit(Group group);
}

public interface IStep { void Accept(IVisitor visitor); }

public record Work(string Text) : IStep
{
    public void Accept(IVisitor visitor) => visitor.Visit(this);
}
#endregion

public record Group(string Name, params IReadOnlyList<IStep> Steps) : IStep
{
    public void Accept(IVisitor visitor) => visitor.Visit(this);
}

#region visitor
public class TextVisitor : IVisitor
{
    public string Text { get; private set; } = "";

    public void Visit(Work work) => Text += $"- {work.Text}\n";

    public void Visit(Group group)
    {
        Text += $"{group.Name}:\n";
        foreach (var step in group.Steps)
            step.Accept(this);
    }
}
#endregion
