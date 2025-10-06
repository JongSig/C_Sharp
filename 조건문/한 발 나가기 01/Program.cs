// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        string str = "123";
        int number;

        bool result = int.TryParse(str, out number);

        if(result)
        {
            Console.WriteLine("변환 성공! 숫자: " + number);
        }
        else
        {
            Console.WriteLine("변환 실패!");
        }
    }
}
