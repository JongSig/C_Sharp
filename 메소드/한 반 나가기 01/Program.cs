// See https://aka.ms/new-console-template for more information
using System;
class Sum1
{
    public Sum1(int a, int b)
    {
        if (a < b)
        {
            X = a;
            Y = b;
        }
        else
        {
            X = b;
            Y = a;
        }
    }

    private int x;
    public int X
    {
        get { return x; }
        set
        {
            if (value < 10) { x = value; }
            else { Console.WriteLine("잘못된 입력"); }
        }
    }

    private int y;
    public int Y
    {
        get { return y; }
        set
        {
            if (value < 100) { y = value; }
            else
            {
                Console.WriteLine("잘못된 입력");                 
            }
        }
    }

    public int GetFilteredSum()
    {
        int sum = 0;
        for (int i = X; i < Y; i++)
        {
            if (i % 3 != 0 && i % 5 != 0)
            {
                sum += i;
            }
        }
        return sum;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.Write("두 정수를 입력하시오: ");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());

        Sum1 sum = new Sum1(a, b);

        int result = sum.GetFilteredSum();
        Console.WriteLine($"{sum.X}부터 {sum.Y}까지의 합 (3과 5의 배수 제외) : {result}");
    }
}