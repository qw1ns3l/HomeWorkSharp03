using System;

namespace HomeWorkSharp03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1\n");
            Task1.Run();

            Console.WriteLine("\nЗадание 2");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Задание 2\n");
            Task2.Run();

            Console.WriteLine("\nНажмите любую клавишу для перехода к 3 заданию");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Задание 3\n");
            Task3.Run();

            Console.ReadKey();
        }
    }
}

