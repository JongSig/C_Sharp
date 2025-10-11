// See https://aka.ms/new-console-template for more information
using System;
class Progarm
{
    static void Main(string[] args)
    {
        int i = 0;
        int[] intArray = { 52, 273, 32, 65, 103 };

        while( i < intArray.Length)
        {
            Console.WriteLine(i + "번째 요소: " + intArray[i]);

            i++;
        }
    }
}
