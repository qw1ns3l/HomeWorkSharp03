using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public static class Task3
    {
        public static void Run()
        {
            Console.Write("Введите номер автобуса: ");
            string busNumber = Console.ReadLine();

            Console.Write("Введите вместимость автобуса: ");
            int busCapacity = int.Parse(Console.ReadLine());

            Console.Write("Введите скорость автобуса: ");
            double busSpeed = double.Parse(Console.ReadLine());

            Console.Write("Введите объем бака: ");
            double fuelTank = double.Parse(Console.ReadLine());

            Bus bus = new Bus(
                busNumber,
                busCapacity,
                busSpeed,
                fuelTank);

            Console.WriteLine();

            Console.Write("Введите номер троллейбуса: ");
            string trolleyNumber = Console.ReadLine();

            Console.Write("Введите вместимость троллейбуса: ");
            int trolleyCapacity = int.Parse(Console.ReadLine());

            Console.Write("Введите скорость троллейбуса: ");
            double trolleySpeed = double.Parse(Console.ReadLine());

            Console.Write("Введите ёмкость аккумулятора: ");
            double battery = double.Parse(Console.ReadLine());

            Trolleybus trolleybus = new Trolleybus(
                trolleyNumber,
                trolleyCapacity,
                trolleySpeed,
                battery);

            Console.WriteLine("\nИнформация:\n");

            bus.ShowInfo();

            Console.WriteLine("------------------");

            trolleybus.ShowInfo();
        }
    }
}

