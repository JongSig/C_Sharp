// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        for(int i = 1; i <= 100; i++)
        {
            bool isMultipleOfThreeAndFive = (i % 3 == 0 && i % 5 == 0) ? true : false;

            Console.Write(isMultipleOfThreeAndFive ? i.ToString() : " ");
        }
    }
}