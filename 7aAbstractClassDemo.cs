using System;
namespace AbstractClassDemo
{
    abstract class Animal
    {
        public abstract void Sound();
        public void Eat()
        {
            Console.WriteLine("Animal is Eating...");
        }
    }
    class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Woof!");
        }
    }
    class Program
    {
        static void Main()
        {
            Dog d = new Dog();
            Console.WriteLine("\nAbstract Class Demo");
            d.Sound();
            d.Eat();
            Console.WriteLine("\nLab No.    : 7");
            Console.WriteLine("Name       : Kailash Pantha");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}