using System;

namespace Workshop5
{
    internal class Bike : VehicleAbstract
    {
        // Implement StartEngine
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started");
        }

        // Implement StopEngine
        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped");
        }
    }
}
