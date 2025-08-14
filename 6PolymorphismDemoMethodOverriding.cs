using System;
namespace DynamicPolymorphismMethodOverriding
{
    class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }

    class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Dog barks");
        }
    }

    class Program
    {
        static void Main()
        {
            Animal a = new Dog();
            // base class reference, derived class object
            a.Sound();            // Calls Dog's overridden Sound() method at runtime
            Console.WriteLine("\nLab No.    : 6");
            Console.WriteLine("Name         : Kailash Pantha ");
            Console.WriteLine("Roll No.     : 10");
        }
    }

}