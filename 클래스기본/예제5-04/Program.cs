// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        List<int> list = new List<int>() { 52, 27, 52, 32, 64, 32, 33, 52, 273, 52, 32, 64 };

        list.Remove(32);
        foreach(var item in list)
        {
            Console.WriteLine("Count: " + list.Count + "\titem: " + item);
        }
        Console.WriteLine("-------");

        list.Remove(32);
        foreach (var item in list)
        {
            Console.WriteLine("Count: " + list.Count + "\titem: " + item);
        }
        Console.WriteLine("-------");

        list.Remove(32);
        foreach (var item in list)
        {
            Console.WriteLine("Count: " + list.Count + "\titem: " + item);
        }

    }
}
