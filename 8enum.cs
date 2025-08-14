using System;

namespace EnumDemo
{
    class Program
    {
        // Define an enumeration for user roles
        enum UserRole { Admin, Moderator, User, Guest }

        static void Main()
        {
            UserRole role = UserRole.User;

            switch (role)
            {
                case UserRole.Admin:
                    Console.WriteLine("\nWelcome, Admin! You have full access.");
                    break;
                case UserRole.Moderator:
                    Console.WriteLine("\nWelcome, Moderator! You can manage content.");
                    break;
                case UserRole.User:
                    Console.WriteLine("\nWelcome, User! You can view content.");
                    break;
                case UserRole.Guest:
                    Console.WriteLine("\nWelcome, Guest! Please sign up.");
                    break;
                default:
                    Console.WriteLine("\nInvalid role.");
                    break;
            }

            Console.WriteLine("\nLab No.    : 8");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}