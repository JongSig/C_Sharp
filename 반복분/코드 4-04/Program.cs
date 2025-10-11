// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        int[] intArray = { 52, 273, 32, 65, 103 };

        intArray[0] = 0;

        Console.WriteLine(intArray[0]);
        Console.WriteLine(intArray[1]);
        Console.WriteLine(intArray[2]);
        Console.WriteLine(intArray[3]);
        Console.Write(intArray[4]);

    }
}