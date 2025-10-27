// See https://aka.ms/new-console-template for more information
using System;
using System.ComponentModel;

namespace BoxProperty
{
    class Program
    {
        class Box
        {
            private int base1;
            public int Base
            {
                get { return base1; }
                set
                {
                    if (value > 0) { base1 = value; }
                    else { Console.WriteLine("너비는 자연수를 입력해주세요"); }
                }
            }

            private int width;
            public int Width
            {
                get { return width; }
                set
                {
                    if (value > 0) { width = value; }
                    else { Console.WriteLine("너비는 자연수를 입력해주세요"); }
                }
            }

            public int height;
            public int Height
            {
                get { return height; }
                set
                {
                    if (value > 0) { height = value; }
                    else { Console.WriteLine("높이는 자연수를 입력해주세요"); }
                }
            }
            public Box(int width, int height, int base1)
            {
                Width = width;
                Height = height;
                Base = base1;
            }

            public int Area() { return this.width * this.height * this.base1; }
        }
        static void Main(string[] args)
        {
            Box box = new Box(-10, -20, -20);

            box.Width = 20;
            box.Height = 30;
            box.Base = 30;
            Console.WriteLine("넓이는 " + box.Area());
        }
    }
}
