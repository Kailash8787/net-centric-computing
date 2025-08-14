using System;
namespace PropertyDemo
{
    class Student
    {
        //Auto-implemented Property
        public string Name { get; set; }
        public int Age {get; set;}
        
        //Read only property
        public string College { get; }
        
        public Student(string name, int age, string college)
        {
            Name = name;
            Age = age;
            College = college;
        }
        
        public void Display()
        {
            Console.WriteLine("\nName : "+Name  + "\nAge : "+Age+"\nCollege : "+College);
        }
    }
    class Program
    {
        public static void Main(string[] args)
        {
            Student S1 = new Student("Kailash Pantha", 23, "Nagarjuna College of IT");
            S1.Display();
            Console.WriteLine("\nLab No.    : 2");
            Console.WriteLine("Name       : Kailash Pantha");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}