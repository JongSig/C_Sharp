// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        string input;
        do
        {
            Console.Write("입력(exit을 입ㄺ함ㄴ 종료): ");
            input = Console.ReadLine();
        } while (input != "exit");
    }
}
