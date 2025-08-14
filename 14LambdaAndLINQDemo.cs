using System;
using System.Collections.Generic;
using System.Linq;

namespace LandaExpressionWithLinq
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> cities = new List<string> { "KTM", "Lalitpur", "Bhaktapur" };
            var purCities = cities.Where(city => city.EndsWith("pur"));
            Console.WriteLine("\nPur cities : ");
            foreach (var city in purCities)
            {
                Console.WriteLine(city);
            }
            Console.WriteLine("\nLab No.    : 14");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}