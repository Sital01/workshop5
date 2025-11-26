using System;

namespace WorkShop5
{
    internal abstract class ElectronicDevice
    {
        // Private fields
        private string brand;
        private double price;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        // Constructor
        public ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        // Abstract method to display device info
        public abstract void ShowInfo();
    }
}
