using HTn_1_1;
using System.Diagnostics;

public class Electronics : Product
{
    private const decimal DiscountRate = 0.10m; 

    public Electronics(string name, decimal price) : base(name, price)
    {
    }

    public override decimal CalculateDiscount()
    {
        return Price * DiscountRate;
    }
}