using OOP_Tasks;
using System;

class Program
{
    static void Main()
    {
        var money = new Money(125, 90);
        var product = new Product("Шоколад", money);

        Console.WriteLine(product);
        product.IncreasePrice(10, 50);
        Console.WriteLine("Після підвищення: " + product);

        product.DecreasePrice(5, 70);
        Console.WriteLine("Після зниження: " + product);
    }
}
