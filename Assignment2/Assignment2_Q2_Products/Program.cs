using Assignment2_Q2;
namespace Assignment2_Q2_Products
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Product genericProduct = new Product(101, "Classic Leather Backpack", 49.99);
            Console.WriteLine("Displaying Base Class Object:");
            genericProduct.DisplayInfo();

            Console.WriteLine("\n=================================");

            ElectronicsProduct techProduct = new ElectronicsProduct(202, "UltraWide Monitor", 349.99, "ViewSonic", 3);
            Console.WriteLine("Displaying Derived Class Object:");
            techProduct.DisplayInfo();

            Console.WriteLine("\n=================================");

            Console.WriteLine("Demonstrating Polymorphism:");
            Product polymorphicProduct = new ElectronicsProduct(303, "Wireless Earbuds", 79.99, "AudioPhile", 1);
            polymorphicProduct.DisplayInfo();
        }
    }
}
