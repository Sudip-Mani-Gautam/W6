public delegate double DiscountStrategy(double price);

class Program
{
    public static double NoDiscount(double price) => price;
    public static double TenPercentDiscount(double price) => price - price * 0.10;
    public static double TwentyPercentDiscount(double price) => price - price * 0.20;

    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);

    static void Main(string[] args)
    {
        double price = 1000;

        Console.WriteLine(CalculateFinalPrice(price, NoDiscount));
        Console.WriteLine(CalculateFinalPrice(price, TenPercentDiscount));
        Console.WriteLine(CalculateFinalPrice(price, TwentyPercentDiscount));
        Console.WriteLine(CalculateFinalPrice(price, p => p - (p * 0.30)));  // Lambda
    }
}
