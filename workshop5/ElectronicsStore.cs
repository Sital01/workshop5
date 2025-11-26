using System;
using System.Collections.Generic;

namespace WorkShop5
{
    internal class ElectronicsStore
    {
        // List to maintain ElectronicDevice objects
        private List<ElectronicDevice> devices;

        // Constructor
        public ElectronicsStore()
        {
            devices = new List<ElectronicDevice>();
        }

        // Add device
        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Device added to store: {device.Brand}");
        }

        // Remove device
        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
                Console.WriteLine($"Device removed from store: {device.Brand}");
            else
                Console.WriteLine($"Device not found: {device.Brand}");
        }

        // Display all devices info
        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("\nELECTRONICS STORE INVENTORY");

            if (devices.Count == 0)
            {
                Console.WriteLine("No devices in store.");
                return;
            }

            for (int i = 0; i < devices.Count; i++)
            {
                Console.WriteLine($"\nDevice{i + 1}:");
                devices[i].ShowInfo();

                // Downcast to call child-specific methods
                if (devices[i] is Laptop laptop)
                    laptop.TurnOnBattery();
                else if (devices[i] is Smartphone phone)
                    phone.EnableCamera();
            }

            Console.WriteLine("");
        }
    }
}
