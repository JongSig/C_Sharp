// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Change(int input) 
    {
        input = 20;
    }
    static void Main(string[] args)
    {
        int a = 10;
        Change(a);
        Console.WriteLine(a);
    }
}
