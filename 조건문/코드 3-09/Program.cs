// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();
        int nmber = int.Parse(input);

        Console.WriteLine(nmber > 0 ? "자연수입니다." : "자연수가 아닙니다.");
    }
}