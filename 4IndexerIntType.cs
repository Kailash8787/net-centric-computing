using System;
namespace IndexerIntTypeDemo
{

    class Program
    {
        class Fruit
        {
            private string[] names = new string[5];
            public string this[int i]
            {
                get { return names[i]; }
                set { names[i] = value; }
            }
        }
        static void Main()
        {
            Fruit fruit = new Fruit();
            fruit[0] = "banana";
            fruit[1] = "mango";
            fruit[2] = "apple";
            fruit[3] = "orange";
            fruit[4] = "kiwi";

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Fruit {i + 1} : " + fruit[i]);
            }
            Console.WriteLine("\nLab No.    : 4");
            Console.WriteLine("Name       : Kailash Pantha");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}