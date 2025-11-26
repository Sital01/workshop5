using System;

namespace WorkShop5
{
    internal class Laptop : ElectronicDevice
    {
        // Constructor
        public Laptop(string brand, double price) : base(brand, price) { }

        // Extra method specific to Laptop
        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand}'s laptop battery is now turned on.");
        }

        // Override abstract method
        public override void ShowInfo()
        {
            Console.WriteLine("Laptop Details:");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Price: ${Price}");
        }
    }
}
