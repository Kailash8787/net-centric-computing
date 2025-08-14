using System;
using System.Threading.Tasks;

namespace AsyncAwait
{
    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("\nAsync-await demo : ");
            Console.WriteLine("Fetching data...");
            string result = await FetchDataAsync();
            Console.WriteLine("Data received : " + result);

            Console.WriteLine("\nLab No.    : 17");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }

        static async Task<string> FetchDataAsync()
        {
            await Task.Delay(3000);
            return "Data from the server";
        }
    }
}