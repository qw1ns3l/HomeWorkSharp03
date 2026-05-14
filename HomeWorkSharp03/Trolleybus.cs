using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Trolleybus : PublicTransport
    {
        private double batteryCapacity;

        public Trolleybus(string number, int capacity,
            double speed, double batteryCapacity)
            : base(number, capacity, speed)
        {
            this.batteryCapacity = batteryCapacity;
        }

        public double CalculateDistance()
        {
            return (batteryCapacity / 200) * 70;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Троллейбус:");
            base.ShowInfo();
            Console.WriteLine($"Ёмкость аккумулятора: {batteryCapacity}");
            Console.WriteLine($"Расстояние: {CalculateDistance()} км");
        }
    }
}

