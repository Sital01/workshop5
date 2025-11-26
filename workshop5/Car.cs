using System;

namespace WorkShop5
{
    internal class Car : Vehicle
    {
        // Unique field for Car
        public int Seats { get; set; }

        // Constructor
        public Car(string brand, int speed, int seats) : base(brand, speed)
        {
            Seats = seats;
        }

        // Override DisplayInfo to include unique field
        public override void DisplayInfo()
        {
            Console.WriteLine("Car Information:");
            base.DisplayInfo();
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}
