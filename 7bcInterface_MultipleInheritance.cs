using System;
namespace InterfaceWithMultipleInheritance
{
    interface Vehicle
    {
        void Start();
        void Stop();
    }
    class Bike : Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Bike started..");
        }
        public void Stop()
        {
            Console.WriteLine("Bike stopped..");
        }
    }
    class Car : Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Car started..");
        }
        public void Stop()
        {
            Console.WriteLine("Car stopped..");
        }
    }
    class Program
    {
        static void Main()
        {
            Console.WriteLine();
            Vehicle v1 = new Bike();
            v1.Start();
            v1.Stop();
            Vehicle v2 = new Car();
            v2.Start();
            v2.Stop(); 
            
            Console.WriteLine("\nLab No.    : 7");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}