// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    class Product
    {
        public string name;
        public int price;
    }

    static void Main(string[] args)
    {
        Product productA = new Product() { name = "감자", price = 2000 };
        Product productB = new Product() { name = "고구마", price = 3000 };

        Console.WriteLine(productA.name + " : " +  productA.price);
        Console.WriteLine(productB.name + " : " + productA.price);
    }
}