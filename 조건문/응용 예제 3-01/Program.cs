// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("입력: ");
        String line = Console.ReadLine();

        if(line.Contains("안녕"))
        {
            Console.WriteLine("안녕하세요....!");
        }
        else
        {
            Console.WriteLine("네..?^^?");
        }
    }
}
