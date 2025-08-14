
using System;
using System.Collections;
using System.Collections.Generic;

namespace CollectionsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // a) Non-generic collection - ArrayList
            ArrayList arrList = new ArrayList();
            arrList.Add(100);
            arrList.Add("Hello");
            arrList.Add(3.14);

            Console.WriteLine("\nNon-Generic Collection (ArrayList)");
            foreach (var item in arrList)
            {
                Console.WriteLine(item);
            }

            // b) Generic collection - List<int>
            List<int> intList = new List<int> { 10, 20, 30, 40 };

            Console.WriteLine("\nGeneric Collection (List<int>)");
            foreach (int num in intList)
            {
                Console.WriteLine(num);
            }

            // Required lab info
            Console.WriteLine("\nLab No.    : 10");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}
