using System;

namespace WorkShop5
{
    internal class Motorcycle : Vehicle
    {
        // Unique field for Motorcycle
        public bool HasSidecar { get; set; }

        // Constructor
        public Motorcycle(string brand, int speed, bool hasSidecar) : base(brand, speed)
        {
            HasSidecar = hasSidecar;
        }

        // Override DisplayInfo to include unique field
        public override void DisplayInfo()
        {
            Console.WriteLine("Motorcycle Information:");
            base.DisplayInfo();
            Console.WriteLine($"Has Sidecar: {(HasSidecar ? "Yes" : "No")}");
        }
    }
}
