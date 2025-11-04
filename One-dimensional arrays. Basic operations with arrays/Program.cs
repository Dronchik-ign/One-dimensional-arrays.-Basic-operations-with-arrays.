using System;
using System.Text;

class Program
{
    static void Main()
    {
        System.Console.OutputEncoding = Encoding.UTF8;
        Console.Write("Введіть розмір масиву N: ");
        int N = int.Parse(Console.ReadLine());

        int[] array = new int[N];
        Random rand = new Random();
        Console.WriteLine("Згенерований масив:");
       
        for (int i = 0; i < N; i++)
        {
            array[i] = rand.Next(-250, 251); // числа від -100 до 100
            Console.Write(array[i] + " ");

        }

        int countNegative = 0;
        int productNegative = 1;
        bool hasNegative = false;

        for (int i = 0; i < N; i++)
        {
            if (array[i] < 0)
            {
                countNegative++;
                productNegative *= array[i];
                hasNegative = true;
            }
        }

        Console.WriteLine($"Кількість від’ємних елементів: {countNegative}");
        Console.WriteLine();

        if (hasNegative)
            Console.WriteLine($"Добуток від’ємних елементів: {productNegative}");
        else
            Console.WriteLine("Від’ємних елементів немає, добуток не обчислюється.");
    }
}
