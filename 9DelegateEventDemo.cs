using System;

namespace DelegateEventDemo
{
    // a) Delegate declaration
    public delegate void GreetDelegate(string name);

    // f) Event publisher class
    class Button
    {
        public event Action Click; // f) Event using Action delegate

        public void Press()
        {
            Console.WriteLine("Button is pressed.");
            Click?.Invoke(); // Trigger the event
        }
    }

    class Program
    {
        // Method for delegate
        static void SayHello(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        // Another method for delegate
        static void SayWelcome(string name)
        {
            Console.WriteLine($"Welcome, {name}!");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Delegate and Event Demonstration ===");

            // a) Single Delegate
            GreetDelegate greet = SayHello;
            greet("Ram");

            // b) Multicast Delegate
            greet += SayWelcome;
            Console.WriteLine("\nMulticast Delegate Output:");
            greet("Ram");

            // c) Func Delegate (returns a value)
            Func<int, int, int> add = (x, y) => x + y;
            int sum = add(5, 7);
            Console.WriteLine($"\nSum using Func delegate: {sum}");

            // d) Action Delegate (void return)
            Action<string> print = message => Console.WriteLine($"Action: {message}");
            print("This is an Action delegate example.");

            // e) Anonymous Method using delegate keyword
            GreetDelegate anonGreet = delegate(string name)
            {
                Console.WriteLine($"Anonymous Method says Hi, {name}!");
            };
            anonGreet("Laxman");

            // f) Event demonstration
            Button btn = new Button();
            btn.Click += () => Console.WriteLine("Button clicked event handled.");
            Console.WriteLine("\nEvent Trigger:");
            btn.Press();

            // Required lab info
            Console.WriteLine("\nLab No.    : 9");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}