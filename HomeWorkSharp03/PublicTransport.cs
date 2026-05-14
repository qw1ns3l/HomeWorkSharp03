using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class PublicTransport
    {
        private string number;
        private int capacity;
        private double speed;

        public PublicTransport(string number,
            int capacity, double speed)
        {
            this.number = number;
            this.capacity = capacity;
            this.speed = speed;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Номер: {number}");
            Console.WriteLine($"Вместимость: {capacity}");
            Console.WriteLine($"Скорость: {speed}");
        }
    }
}

