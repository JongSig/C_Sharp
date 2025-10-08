// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("방향키를 눌러보세요! (EXC 종료) ");

        while (true)
        {
            ConsoleKeyInfo info = Console.ReadKey(true);

            if(info.Key == ConsoleKey.Escape)
            {
                Console.WriteLine("종료합니다.");
                break;
            }


            switch (info.Key)
            {
                case ConsoleKey.UpArrow:
                    Console.WriteLine("위로 이동");
                    break;
                case ConsoleKey.DownArrow:
                    Console.WriteLine("아래로 이동");
                    break;
                case ConsoleKey.RightArrow:
                    Console.WriteLine("오른쪽으로 이동");
                    break;
                case ConsoleKey.LeftArrow:
                    Console.WriteLine("왼쪽으로 이동");
                    break;
                default:
                    Console.WriteLine();
                    Console.WriteLine("다른 키를 눌렀습니다.");
                    break;
            }
        }
    }
}