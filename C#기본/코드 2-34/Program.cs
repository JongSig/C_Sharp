// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(String[] args)
    {
        Console.WriteLine("int: \t" + sizeof(int));
        Console.WriteLine("long: \t" + sizeof(long));
        Console.WriteLine("float: \t" + sizeof(float));
        Console.WriteLine("double: " + sizeof(double));
        Console.WriteLine("char: \t"+ sizeof(char));
    }
}