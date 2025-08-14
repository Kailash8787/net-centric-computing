using System;

namespace StructureDemo
{
    struct Rectangle
    {
        public int length;
        public int breadth;
        public Rectangle(int length, int breadth)
        {
            this.length = length;
            this.breadth = breadth;
        }
        public int GetArea()
        {
            return length * breadth;
        }
        public void Display()
        {
            Console.WriteLine($"Area of rectangle having length {length} and breadth {breadth} is {GetArea()}.");
        }
    };

    class Program
    {
        static void Main()
        {
            Console.WriteLine("\nStructure Demo :");
            Rectangle r1 = new Rectangle(4, 5);
            Rectangle r2 = new Rectangle(5, 6);
            r1.Display();
            r2.Display();
            Console.WriteLine("\nLab No.    : 8");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}
