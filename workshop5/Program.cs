using System;
using WorkShop5;

namespace Workshop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1: Bank Account
            Console.WriteLine("Bank Account");

            BankAccount myAccount = new BankAccount("ACC1111", 1000);

            // Display account number
            Console.WriteLine("Account Number: " + myAccount.AccountNumber);

            // Deposit and withdraw
            myAccount.Deposit(500);
            myAccount.Withdraw(200);

            // Show remaining balance
            Console.WriteLine("Remaining Balance: " + myAccount.Balance);
            Console.WriteLine();

            //Task 2: Vehicle Classes

            Console.WriteLine("Vehicle");
            Console.WriteLine();

            // Create objects
            Car myCar = new Car("Toyota", 180, 5);
            Motorcycle myMotorcycle = new Motorcycle("Honda", 200, false);

            // Demonstrate Car methods
            Console.WriteLine("Testing Car:");
            myCar.Start();
            myCar.DisplayInfo();
            myCar.Stop();

            Console.WriteLine("\nTesting Motorcycle:");
            myMotorcycle.Start();
            myMotorcycle.DisplayInfo();
            myMotorcycle.Stop();

            // Demonstrate polymorphism
            Console.WriteLine("\nDemonstrating Polymorphism:");
            Vehicle[] vehicles = { myCar, myMotorcycle };

            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine();
                vehicle.Start();
                vehicle.DisplayInfo();
                vehicle.Stop();
            }
            Console.WriteLine();


            //Task 3: Printer
            Console.WriteLine("Printer");

            Printer printer = new Printer();

            printer.Print("Welcome to Workshop 5!");
            printer.Print(123);
            printer.Print("Workshop 5", 3);
            Console.WriteLine();

            //Task 3: Teacher
            Console.WriteLine("Teacher");

            // Create a NepaliTeacher object
            NepaliTeacher nepaliTeacher = new NepaliTeacher { Name = "Sita" };
            Console.WriteLine("Nepali Teacher: " + nepaliTeacher.Name);
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();
            Console.WriteLine();

            // Create an EnglishTeacher object
            EnglishTeacher englishTeacher = new EnglishTeacher { Name = "Ram" };
            Console.WriteLine("English Teacher: " + englishTeacher.Name);
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();
            Console.WriteLine();

            //Task 4: Abstract Vehicles
            Console.WriteLine("Abstract Vehicles");

            // Create a CarAbstract object
            CarAbstract abstractCar = new CarAbstract();
            abstractCar.Display();
            abstractCar.StartEngine();
            abstractCar.StopEngine();
            Console.WriteLine();

            // Create a Bike object
            Bike abstractBike = new Bike();
            abstractBike.Display();
            abstractBike.StartEngine();
            abstractBike.StopEngine();
            Console.WriteLine();

            //Task 5: Electronics Store

            // Create store
            ElectronicsStore store = new ElectronicsStore();

            // Create devices
            Laptop laptop1 = new Laptop("Dell", 1500.99);
            Laptop laptop2 = new Laptop("HP", 999.50);
            Smartphone phone1 = new Smartphone("Apple", 1299.00);
            Smartphone phone2 = new Smartphone("Samsung", 599.99);

            // Add devices to store
            Console.WriteLine("Electronics Devices Added");
            Console.WriteLine("");
            store.AddDevice(laptop1);
            store.AddDevice(phone1);
            store.AddDevice(laptop2);
            store.AddDevice(phone2);

            // Display all devices
            store.ShowAllDeviceDetails();

            // Remove a device
            Console.WriteLine("Removing a device");
            store.RemoveDevice(laptop2);

            // Show updated inventory
            store.ShowAllDeviceDetails();
        }

    }
}




