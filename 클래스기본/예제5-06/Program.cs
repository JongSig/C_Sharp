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
        Product product = new Product();

        product.name = "감자";
        product.price = 2000;

        Console.WriteLine(product.name + " : " + product.price + "원");
    }
}
