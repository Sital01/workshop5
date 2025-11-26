using System;

namespace WorkShop5
{
    internal class Smartphone : ElectronicDevice
    {
        // Constructor
        public Smartphone(string brand, double price) : base(brand, price) { }

        // Extra method specific to Smartphone
        public void EnableCamera()
        {
            Console.WriteLine($"{Brand}'s smartphone camera is now enabled.");
        }

        // Override abstract method
        public override void ShowInfo()
        {
            Console.WriteLine("Smartphone Details:");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Price: ${Price}");
        }
    }
}
