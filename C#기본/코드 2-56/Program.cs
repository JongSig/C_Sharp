// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(String[] args)
    {
        long longNumber = 2147483647L + 2147483647L;
        int intNumber = (int)longNumber;
        Console.WriteLine(intNumber);
    }
}
