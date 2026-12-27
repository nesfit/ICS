namespace Lecture12.Patterns;

#region classes
public interface IOrderState
{
    IOrderState Next();
    IOrderState Cancel() => throw new InvalidOperationException("Too late to cancel.");
}

public class Waiting : IOrderState
{
    public IOrderState Next() => new Cooking();
    public IOrderState Cancel() => new Cancelled();
}

public class Cooking : IOrderState { public IOrderState Next() => new Served(); }
#endregion

public class Served : IOrderState
{
    public IOrderState Next() => throw new InvalidOperationException("The order is finished.");
}

public class Cancelled : IOrderState
{
    public IOrderState Next() => throw new InvalidOperationException("The order is cancelled.");
}

#region order
public class Order
{
    public IOrderState State { get; private set; } = new Waiting();

    public void Next() => State = State.Next();
    public void Cancel() => State = State.Cancel();
}
#endregion

public enum Status { Waiting, Cooking, Served, Cancelled }

public enum Action { Next, Cancel }

public static class StatusExtensions
{
    #region switch
    public static Status After(this Status status, Action action) => (status, action) switch
    {
        (Status.Waiting, Action.Next)   => Status.Cooking,
        (Status.Waiting, Action.Cancel) => Status.Cancelled,
        (Status.Cooking, Action.Next)   => Status.Served,
        _ => throw new InvalidOperationException($"{action} is not possible when {status}.")
    };
    #endregion
}
