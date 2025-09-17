using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list to hold various product types
        var products = new List<Product>
        {
            new Electronics("Laptop", 1200.00m),
            new Furniture("Dining Table", 500.00m),
            new Electronics("Smartphone", 800.00m),
            new Furniture("Office Chair", 250.00m)
        };

        // Iterate through the list and calculate the discount for each product
        foreach (var product in products)
        {
            decimal discount = product.CalculateDiscount();
            decimal finalPrice = product.Price - discount;

            Console.WriteLine($"{product.Name} (Type: {product.GetType().Name})");
            Console.WriteLine($"  Original Price: {product.Price:C}");
            Console.WriteLine($"  Discount: {discount:C}");
            Console.WriteLine($"  Final Price: {finalPrice:C}");
            Console.WriteLine("------------------------------------------");
        }
    }
}