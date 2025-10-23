// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(String[] args)
    {
        List<int> listB = new List<int>() { 52, 273, 32, 64 };
        foreach (var item in listB)
        {
            Console.WriteLine("Count: " + listB.Count + "\titem: " + item);
        }
    }
}
