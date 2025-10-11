// See https://aka.ms/new-console-template for more information
using System;
/*class Program
{
    static void Main(string[] args)
    {
        bool state = true;
        while(state)
        {
            ConsoleKeyInfo info = Console.ReadKey();
            switch (info.Key)
            {
                case ConsoleKey.UpArrow:
                    Console.WriteLine("위로 이동");
                    break;
                case ConsoleKey.RightArrow:
                    Console.WriteLine("오른쪽으로 이동");
                    break;
                case ConsoleKey.DownArrow:
                    Console.WriteLine("아래로 이동");
                    break;
                case ConsoleKey.LeftArrow:
                    Console.WriteLine("왼쪽으로 이동");
                    break;
                case ConsoleKey.X:
                    state = false;
                    break;
            }
        }
    }
}*/

class Program
{
    static void Main(string[] args)
    {
        int i = 10;
        while((i--) > 0)
        {
            Console.WriteLine(i);
        }
    }
}