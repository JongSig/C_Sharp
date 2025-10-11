// See https://aka.ms/new-console-template for more information
using System;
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

class Program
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
}

