// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(String[] args)
    {
        var number = 10.2;
        number = "변경";

        Console.Write((number).GetType());
    }
}
