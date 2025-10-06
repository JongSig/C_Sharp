// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("숫자 입력: ");
        int input;
        bool result = int.TryParse(Console.ReadLine(), out input);

        if(!result)
        {
            Console.WriteLine("숫자가 아닙니다!");
            return;
        }

        if(input % 2 == 0)
        {
            Console.WriteLine("짝수입니다!");
        }
        else
        {
            Console.WriteLine("홀수입니다!");
        }
    }
}