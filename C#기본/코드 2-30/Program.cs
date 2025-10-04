// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(String[] args)
    {
        double a = 52.273;
        double b = 103.32;

        Console.WriteLine(a + b);
        Console.WriteLine((a - b).ToString("F3"));
        Console.WriteLine(a * b);
        Console.WriteLine(a / b);
    }
}