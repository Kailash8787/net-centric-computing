using System;
using System.Linq;

namespace LINQDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 10, 15, 20, 25, 30 };

            // LINQ query to select numbers greater than 15
            var filteredNumbers = from num in numbers
                                  where num > 15
                                  select num;

            Console.WriteLine("Numbers greater than 15:");

            foreach (var num in filteredNumbers)
            {
                Console.WriteLine(num);
            }

            // Another example using LINQ method syntax to get squares
            var squares = numbers.Select(x => x * x);

            Console.WriteLine("\nSquares of all numbers:");

            foreach (var square in squares)
            {
                Console.WriteLine(square);
            }

            // Required lab info
            Console.WriteLine("\nLab No.    : 13");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}