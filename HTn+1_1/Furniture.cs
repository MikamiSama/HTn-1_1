using System.Diagnostics;

public class Furniture : Product
{
    private const decimal DiscountRate = 0.15m; 
    public Furniture(string name, decimal price) : base(name, price)
    {
    }

    public override decimal CalculateDiscount()
    {
        return Price * DiscountRate;
    }
}