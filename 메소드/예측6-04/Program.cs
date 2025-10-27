// See https://aka.ms/new-console-template for more information
using System;

class Box
{
    private int width;
    private int height;
    public int Width
    {
        get { return width; }
        set
        {
            if (value > 0) { width = value; }
            else { Console.WriteLine("너비는 자연수를 입력해주세요."); }
        }
    }

    public int Height
    {
        get { return height; }
        set
        {
            if (value > 0) { height = value; }
            else { Console.WriteLine("높이는 자연수릴 입력해주세요."); }
        }
    }

    public Box(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public int Area() { return this.width * this.Height; }
}
class Program
{
    static void Main(string[] args)
    {
        Box box = new Box(-10, 20);

        box.Width = 20;
        box.Height = 30;
        Console.WriteLine("넗이는  " + box.Area());
    }
}