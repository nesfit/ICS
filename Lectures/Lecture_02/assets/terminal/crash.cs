PrintPrice("12");
PrintPrice("free");

static void PrintPrice(string text)
{
    int price = ParsePrice(text);
    Console.WriteLine($"{price} CZK");
}

static int ParsePrice(string text)
{
    return int.Parse(text);
}
