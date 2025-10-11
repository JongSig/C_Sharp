// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static int GCD(int a, int b)
    {
        // 유클리우드 호제법
        while(b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
    static void Main(string[] args)
    {
        Console.Write("첫 번째 수 : ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("두 번째 수 : ");
        int b = int.Parse(Console.ReadLine());

        int gcd = GCD(a, b);
        Console.Write($"최대 공약수 : {gcd}");
    }
}
