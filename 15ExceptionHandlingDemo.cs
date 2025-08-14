using System;

namespace ExceptionHandlingDemo
{
    // c) Custom Exception class
    public class NegativeNumberException : Exception
    {
        public NegativeNumberException(string message) : base(message) { }
    }

    class Program
    {
        // b) Method demonstrating throw keyword
        static int SquareRoot(int number)
        {
            if (number < 0)
            {
                throw new NegativeNumberException("Cannot calculate square root of a negative number.");
            }
            return (int)Math.Sqrt(number);
        }

        static void Main(string[] args)
        {
            // a) Exception handling using try, catch, finally
            try
            {
                Console.Write("Enter a number to calculate square root: ");
                int input = int.Parse(Console.ReadLine());

                int result = SquareRoot(input);
                Console.WriteLine($"Square root: {result}");
            }
            catch (FormatException fe)
            {
                Console.WriteLine("Input format is invalid. Please enter a valid integer.");
            }
            catch (NegativeNumberException ne)
            {
                Console.WriteLine($"Custom Exception Caught: {ne.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Exception Caught: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Execution of try-catch block finished.");
            }

            // Required lab info
            Console.WriteLine("\nLab No.    : 15");
            Console.WriteLine("Name         : Kailash Pantha");
            Console.WriteLine("Roll No.     : 10");
        }
    }
}