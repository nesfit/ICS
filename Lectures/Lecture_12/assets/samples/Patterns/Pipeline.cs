namespace Lecture12.Patterns;

#region pipeline
public delegate string Handler(string order);
public delegate string Behavior(string order, Handler next);

public static class Pipeline
{
    public static Handler Build(Handler last, params Behavior[] behaviors)
    {
        var handler = last;
        foreach (var behavior in behaviors.Reverse())
        {
            var next = handler;
            handler = order => behavior(order, next);
        }
        return handler;
    }
}
#endregion
