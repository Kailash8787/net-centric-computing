using System;
namespace JaggedDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 1, 2, 3, 4 };
            jaggedArray[1] = new int[] { 1, 2, 5 };
            jaggedArray[2] = new int[] { 1, 2, 3, 4, 6 };

            Console.WriteLine();
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                Console.Write("{");
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    Console.Write(" " + jaggedArray[i][j] + " ");
                }
                Console.WriteLine("}");
            }
            Console.WriteLine("\nLab No.    : 3");
            Console.WriteLine("Name       : Kailash Pantha");
            Console.WriteLine("Roll No.   : 10");
        }
    }
}