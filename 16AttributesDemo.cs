using System;

namespace AttributesDemo
{
    // a) Using built-in attribute
    [Obsolete("OldCalculator is obsolete. Use NewCalculator instead.")]
    class OldCalculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
    }

    // b) Custom attribute definition
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string Date { get; }

        public DeveloperInfoAttribute(string developerName, string date)
        {
            DeveloperName = developerName;
            Date = date;
        }
    }

    // Applying custom attribute
    [DeveloperInfo("Ram Sharma", "2025-07-14")]
    class NewCalculator
    {
        public int Multiply(int a, int b)
        {
            return a * b;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            OldCalculator oldCalc = new OldCalculator();
            Console.WriteLine($"Sum: {oldCalc.Add(5, 7)}");

            NewCalculator newCalc = new NewCalculator();
            Console.WriteLine($"Product: {newCalc.Multiply(5, 7)}");

            // Reflection to read custom attribute info
            var type = typeof(NewCalculator);
            var attrs = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
            if (attrs.Length > 0)
            {
                var devInfo = (DeveloperInfoAttribute)attrs[0];
                Console.WriteLine($"\nDeveloper: {devInfo.DeveloperName}");
                Console.WriteLine($"Date     : {devInfo.Date}");
            }

            // Lab info
            Console.WriteLine("\nLab No.    : 16");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}