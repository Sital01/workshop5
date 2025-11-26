using System;

namespace Workshop5
{
    internal class CarAbstract : VehicleAbstract
    {
        // Implement StartEngine
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started");
        }

        // Implement StopEngine
        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped");
        }
    }
}
