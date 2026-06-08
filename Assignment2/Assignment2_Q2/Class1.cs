using System;
namespace Assignment2_Q2
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }

        public Product(int productId, string productName, double price)
        {
            ProductId = productId;
            ProductName = productName;
            Price = price;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("\n--- Product Details ---");
            Console.WriteLine($"ID: {ProductId}");
            Console.WriteLine($"Name: {ProductName}");
            Console.WriteLine($"Price: ${Price:F2}");
        }
    }

    public class ElectronicsProduct : Product
    {
        public string Brand { get; set; }
        public int WarrantyInYears { get; set; }

        public ElectronicsProduct(int productId, string productName, double price, string brand, int warrantyInYears)
            : base(productId, productName, price)
        {
            Brand = brand;
            WarrantyInYears = warrantyInYears;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Warranty: {WarrantyInYears} Year(s)");
        }
    }
}
