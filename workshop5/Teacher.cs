using System;

namespace Workshop5
{
    internal class Teacher
    {
        public string Name { get; set; }

        // Method that can be overridden
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Method that cannot be overridden
        public void SalaryInfo()
        {
            Console.WriteLine("Salary cannot be modified by child classes");
        }
    }
}
