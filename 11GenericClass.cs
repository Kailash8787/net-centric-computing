using System;
using System.Collections.Generic;
namespace GenericClassDemo
{
    class Box<T>
    {
        public T value;
        public Box(T val)
        {
            value = val;
        }
        public void Display()
        {
            Console.WriteLine(value);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Box<int> B1 = new Box<int>(876);
            B1.Display();
            Box<string> B2 = new Box<string>("Hi, I am Kailash Pantha");
            B2.Display();
            Console.WriteLine("\nLab No.    : 11");
            Console.WriteLine("Name       : Kailash Pantha");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}