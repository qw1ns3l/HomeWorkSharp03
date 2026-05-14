using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Bus : PublicTransport
    {
        private double fuelTank;

        public Bus(string number, int capacity,
            double speed, double fuelTank)
            : base(number, capacity, speed)
        {
            this.fuelTank = fuelTank;
        }

        public double CalculateDistance()
        {
            return (fuelTank / 20) * 25;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Автобус:");
            base.ShowInfo();
            Console.WriteLine($"Объем бака: {fuelTank}");
            Console.WriteLine($"Расстояние: {CalculateDistance()} км");
        }
    }
}

