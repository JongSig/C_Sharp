// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    class Student
    {
        public string number;
        public string name;
    }
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();

        while (true) {
            Console.Write("I: 입력, D: 삭제, P: 출력, X: 종료\t");
            Console.Write("선택: ");
            string selectaction = Console.ReadLine();

            switch (selectaction.ToUpper())
            {
                case "I":
                    Console.Write("학번 : ");
                    string number = Console.ReadLine();
                    Console.Write("이름 : ");
                    string name = Console.ReadLine();
                    students.Add(new Student() { number = number, name = name });
                    Console.WriteLine(number + " : " + name);
                    break;
                case "D":
                    Console.Write("삭제할 학번 : ");
                    string number1 = Console.ReadLine();

                    bool found = false;

                    for (int i = 0; i < students.Count; i++)
                    {
                        if (students[i].number == number1)
                        {
                            students.RemoveAt(i);
                            found = true;
                            break;
                        }
                    }
                    if(!found)
                        Console.WriteLine("학번 없음");
                    break;
                case "P":
                    foreach(var item in students)
                    {
                        Console.WriteLine("학번 : " + item.number + "\t이름 : " + item.name);
                    }
                    break;
                case "X":
                    Console.WriteLine("프로그램 종료");
                    return;
                default:
                    Console.WriteLine("잘못된 입력");
                    break;

            }
        }
    }
}
