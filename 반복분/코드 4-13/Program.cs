// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        int[] intArray = { 1, 2, 3, 4, 5, 6 };

        for(int i = intArray.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(intArray[i]);
        }
    }
}
