using System;

namespace IndexerOtherTypeDemo
{
    class FruitPrice
    {
        private int apple, banana, orange, kiwi;

        // String-based Indexer
        public int this[string fruit]
        {
            get
            {
                if (fruit == "apple") return apple;
                else if (fruit == "banana") return banana;
                else if (fruit == "orange") return orange;
                else if (fruit == "kiwi") return kiwi;
                else return -1;
            }
            set
            {
                if (fruit == "apple") apple = value;
                else if (fruit == "banana") banana = value;
                else if (fruit == "orange") orange = value;
                else if (fruit == "kiwi") kiwi = value;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            FruitPrice fruit = new FruitPrice();

            fruit["apple"] = 250;
            fruit["banana"] = 120;
            fruit["orange"] = 200;
            fruit["kiwi"] = 300;

            Console.WriteLine("Apple Price : " + fruit["apple"]);
            Console.WriteLine("Banana Price: " + fruit["banana"]);
            Console.WriteLine("Orange Price: " + fruit["orange"]);
            Console.WriteLine("Kiwi Price  : " + fruit["kiwi"]);

            Console.WriteLine("\nLab No.    : 4");
            Console.WriteLine("Name       : Kailash Pantha");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}