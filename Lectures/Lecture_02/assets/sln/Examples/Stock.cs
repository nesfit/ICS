namespace Examples;

#region args
public class PriceChangedEventArgs(decimal oldPrice, decimal newPrice) : EventArgs
{
    public decimal OldPrice { get; } = oldPrice;
    public decimal NewPrice { get; } = newPrice;
}
#endregion

#region stock
public class Stock
{
    private decimal _price;

    public event EventHandler<PriceChangedEventArgs>? PriceChanged;

    public void ChangePrice(decimal newPrice)
    {
        var args = new PriceChangedEventArgs(_price, newPrice);
        _price = newPrice;
        PriceChanged?.Invoke(this, args);
    }
}
#endregion
