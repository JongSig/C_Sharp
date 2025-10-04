// See https://aka.ms/new-console-template for more information
using System;
public class Program
{
    static void Main(String[] args)
    {
        int num1 = 10;
        Console.WriteLine(num1);
        Console.WriteLine(num1++);
        Console.WriteLine(num1--);
        Console.WriteLine(num1);

        int num2 = 10;
        Console.WriteLine(num2);
        Console.WriteLine(++num2);
        Console.WriteLine(--num2);
        Console.Write(num2);
    }
}
