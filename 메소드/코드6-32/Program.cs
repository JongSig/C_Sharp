// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    class Test
    {
        public int value = 10;
    }
    static void Change(Test input)
    {
        input.value = 20;
    }
    static void Main(string[] args)
    {
        Test test = new Test();
        test.value = 10;
        Change(test);
        Console.WriteLine(test.value);
    }
}