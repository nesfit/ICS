namespace Lecture12.Patterns;

#region composite
public interface IStep
{
    int Minutes { get; }
}

public record Work(string Text, int Minutes) : IStep;

public record Group(string Name, params IReadOnlyList<IStep> Steps) : IStep
{
    public int Minutes => Steps.Sum(step => step.Minutes);
}
#endregion

public static class StepExtensions
{
    #region walk
    public static IEnumerable<Work> Walk(this IStep step)
    {
        if (step is Work work)
            yield return work;

        if (step is Group group)
            foreach (var child in group.Steps)
                foreach (var found in child.Walk())
                    yield return found;
    }
    #endregion

    #region switch
    public static string ToText(this IStep step) => step switch
    {
        Work work => $"- {work.Text}\n",
        Group group => $"{group.Name}:\n" + string.Concat(group.Steps.Select(ToText)),
        _ => throw new NotSupportedException(step.GetType().Name)
    };
    #endregion
}
