using System;
namespace PartialClassDemo
{
    partial class Student
    {
        public string name;
        public int rollno;
        public void DisplayDetails()
        {
            Console.WriteLine($"\nName : {name}\tRollNo : {rollno}");
        }
    }
    partial class Student
    {
        public void Greet()
        {
            Console.WriteLine("Hello, from the partial class!");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.name = "KAILASH PANTHA";
            student.rollno = 19;
            student.DisplayDetails();
            student.Greet();
            Console.WriteLine("\nLab No.    : 8");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}