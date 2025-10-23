// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        Console.WriteLine(random.NextDouble());
        Console.WriteLine(random.NextDouble());
        Console.WriteLine(random.NextDouble());
        Console.WriteLine(random.NextDouble());
    }
}