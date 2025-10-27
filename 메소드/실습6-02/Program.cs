// See https://aka.ms/new-console-template for more information
using System;
using System.Net.Http.Headers;
class Program
{
    class Product
    {
        public static int counter = 0;
        public static int total = 0;
        public int id;
        public string name;
        public int price;
        public Product(string name, int price)
        {
            Product.counter = counter + 1;
            Product.total = total + price;
            this.id = counter;
            this.name = name;
            this.price = price;
        }
    }

    static void Main(string[] args)
    {
        Product productA = new Product("감자", 2000);
        Product productB = new Product("고구마", 3000);

        Console.WriteLine(productA.id + ":" + productA.name + ":" + productA.price);
        Console.WriteLine(productB.id + ":" + productB.name + ":" + productB.price);
        Console.WriteLine(Product.counter + "개 생성되었으며, 가격의 합은 " + Product.total + "원입니다.");
    }
}
