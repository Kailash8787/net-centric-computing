// ﻿using System;

// namespace ConstructorDemo
// {
//     class Student
//     {
//         public string name;
//         public int age;
//         public static string college;

//         // 1. Static Constructor - Called once before any object is created
//         static Student()
//         {
//             college = "Nagarjuna College of IT";
//             Console.WriteLine("\nStatic Constructor called");
//         }

//         // 2. Default Constructor
//         public Student()
//         {
//             name = "Kailash";
//             age = 23;
//             Console.WriteLine("Default Constructor called");
//         }

//         // 3. Parameterized Constructor
//         public Student(string name, int age)
//         {
//             this.name = name;
//             this.age = age;
//             Console.WriteLine("Parameterized Constructor called");
//         }

//         // 4. Copy Constructor
//         public Student(Student S2)
//         {
//             name = S2.name;
//             age = S2.age;
//             Console.WriteLine("Copy Constructor called");
//         }

//         // 5. Partial Copy (Overloaded Copy) Constructor
//         public Student(Student S2, int newAge)
//         {
//             name = S2.name;   // copies only name
//             age = newAge;     // explicit new age
//             Console.WriteLine("Partial Copy Constructor called");
//         }

//         // 6. Private Constructor - Restricts direct instantiation
//         private Student(string secret)
//         {
//             name = "Hidden";
//             age = 0;
//             Console.WriteLine("Private Constructor called");
//         }

//         // Static Method to Access Private Constructor
//         public static Student GetPassword()
//         {
//             return new Student("secret123");
//         }

//         // Display method
//         public void Display()
//         {
//             Console.WriteLine("Name : " + name + "\tAge : " + age + "\tCollege : " + college+"\n");
//         }
//     }

//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             // Creating object using Default Constructor
//             Student S1 = new Student();
//             S1.Display();

//             // Creating object using Parameterized Constructor
//             Student S2 = new Student("Rajan", 21);
//             S2.Display();

//             // Creating object using Copy Constructor
//             Student S3 = new Student(S2);
//             S3.Display();

//             // Creating object using Partial Copy Constructor
//             Student S4 = new Student(S3, 23);
//             S4.Display();

//             // Creating object using Private Constructor via Static Method
//             Student S5 = Student.GetPassword();
//             S5.Display();

//             Console.WriteLine("\nLab No.    : 1");
//             Console.WriteLine("Name       : Kailash Pantha");
//             Console.WriteLine("Roll No.   : 10");
//         }
//     }
// }