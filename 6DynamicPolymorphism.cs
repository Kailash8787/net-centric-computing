using System;

namespace DynamicPolymorphism
{
    class Shape
    {
        public virtual void area()
        {
            Console.WriteLine("Shape class area");
        }

        public void Show()
        {
            Console.WriteLine("Base class Show()");
        }
    }

    class Rectangle : Shape
    {
        private int length;
        private int width;

        public Rectangle(int a = 0, int b = 0)
        {
            length = a;
            width = b;
        }

        // Method Overriding
        public override void area()
        {
            Console.WriteLine("Rectangle class area: " + (length * width));
        }

        // Method Hiding
        public new void Show()
        {
            Console.WriteLine("Derived class Show()");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Shape s = new Rectangle(10, 7);
            s.area();      // Calls overridden method in Rectangle

            s.Show();      // Calls base class method (Shape.Show), because method is hidden not overridden

            Console.WriteLine();

            Rectangle r = new Rectangle(5, 4);
            r.area();      // Calls overridden method
            r.Show();      // Calls hidden method in Rectangle

            Console.WriteLine("\nLab No.    : 6");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}