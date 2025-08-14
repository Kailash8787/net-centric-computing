using System;
using System.IO;

namespace WriteToFileDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "output.txt";

            Console.WriteLine("Enter text to write to file (type 'exit' to stop):");

            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                while (true)
                {
                    string input = Console.ReadLine();

                    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        break;

                    writer.WriteLine(input);
                }
            }

            Console.WriteLine($"\nText has been written to {filePath}");

            // Required lab info
            Console.WriteLine("\nLab No.    : 12");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}