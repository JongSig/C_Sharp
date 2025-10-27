// See https://aka.ms/new-console-template for more information
using System;
class Person
{
    private int age;

    public void SetAge(int value)
    {
        if (value >= 0 && value <= 150)
        {
            age = value;
        }
        else
        {
            Console.WriteLine("유효하지 않은 나이입니다.");
        }
    }

    public int GetAge()
    {
        return age;
    }
}
class Program
{
    static void Main()
    {
        Person p = new Person();
        p.SetAge(30);
        Console.WriteLine(p.GetAge());

        p.SetAge(-5);
        Console.WriteLine(p.GetAge());
    }
}