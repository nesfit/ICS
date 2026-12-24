namespace Examples;

#region kinds
public class Order
{
    public int Id { get; }                          // set only in the constructor
    public string Note { get; set; } = "";          // anyone can change it
    public bool IsPaid { get; private set; }        // changed only by this class
    public required string Customer { get; init; }  // must be set at creation, then fixed
    public string Label => $"{Id}: {Customer}";     // computed on every read

    public Order(int id) => Id = id;

    public void Pay() => IsPaid = true;
}
#endregion

#region primary
public class Table(int seats)
{
    public int Seats { get; } = seats;
}
#endregion
