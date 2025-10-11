// See https://aka.ms/new-console-template for more information
using System;

// 대문자화와 소문자화
/*class Program
{
    static void Main(string[] args)
    {
        string input1 = "potato tomato";
        string input2 = "POTATO TOmato";

        input1 = input1.ToUpper();
        input2 = input2.ToLower();

        Console.WriteLine(input1);
        Console.WriteLine(input2);
    }
}*/

// 문자열 자르기
/*class Program
{
    static void Main(string[] args)
    {
        string input = "감자 고구마 토마토";
        string[] inputs = input.Split(new char[] { ' ' });

        foreach (var item in inputs)
        {
            Console.WriteLine(item);
        }
    }
}*/

// 문장열 양 옆의 공백 제거
/*class Program
{
    static void Main(string[] args)
    {
        string input = "  test         \n";
        Console.WriteLine("::" + input.Trim() + "::");
    }
}*/

// 문자열 합치기
class Program
{
    static void Main(string[] args)
    {
        string[] array = { "감자", "고구마", "토마토", "가지" };
        Console.WriteLine(string.Join(",", array));
    }
}