// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("정수를 2개 입력해주세요.");
        
        Console.Write("A : ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("B : ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("예제 1: 절대값 구하기");

        a = a > 0 ? a : -a;
        b = b > 0 ? b : -b;

        Console.WriteLine("{0} {1}", a, b);

        Console.WriteLine("예제 2: 최대값 구하기");

        int numMax = a > b ? a : b;
        int numMin = a > b ? b : a;

        Console.WriteLine("{0} {1}", numMax, numMin);

        Console.WriteLine("첫 번째 수를 두 번째 수로 나눈 나머지가 홀/짝 판별하기");

        int remainder = numMax % numMin;
        string f = (remainder % 2 == 0) ? "짝수" : "홀수";

        Console.Write("A/B의 나머지는 " + f + "입니다.");

    }
}