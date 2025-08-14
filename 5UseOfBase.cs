using System;

namespace BaseKeywordDemo
{
    class Father
    {
        public string surname;

        // (c) Base class constructor
        public Father(string surname)
        {
            this.surname = surname;
            Console.WriteLine("Father constructor called");
        }

        // Base class method
        public void ShowFatherInfo()
        {
            Console.WriteLine("Father Surname: " + surname);
        }
    }

    class Son : Father
    {
        public string sonName;

        // (c) Calling base class constructor using base keyword
        public Son(string fatherSurname, string sonName)
            : base(fatherSurname)
        {
            this.sonName = sonName;
        }

        public void ShowSonInfo()
        {
            // (a) Accessing base class field using base keyword
            Console.WriteLine("Son has inherited surname from Father: " + base.surname);

            // (b) Calling base class method using base keyword
            base.ShowFatherInfo();

            Console.WriteLine("Son Full Name: " + sonName + " " + base.surname);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Son son = new Son("Pantha", "Kailash");
            son.ShowSonInfo();

            Console.WriteLine("\nLab No.    : 5");
            Console.WriteLine("Name       : Kailash Pantha ");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}