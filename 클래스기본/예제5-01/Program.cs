// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        Console.WriteLine(random.Next(10, 100));
        Console.WriteLine(random.Next(10, 100));
        Console.WriteLine(random.Next(10, 100));
        Console.WriteLine(random.Next(10, 100));
        Console.WriteLine(random.Next(10, 100));
        Console.WriteLine(random.Next(30, 200));
    }
}
