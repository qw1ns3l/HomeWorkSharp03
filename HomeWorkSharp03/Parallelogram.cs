using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Parallelogram : GeometryFigure
    {
        private double a;
        private double b;
        private double height;

        public Parallelogram(double a, double b, double height)
        {
            this.a = a;
            this.b = b;
            this.height = height;
        }

        public override double GetArea()
        {
            return a * height;
        }

        public override double GetPerimeter()
        {
            return 2 * (a + b);
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Параллелограмм");
            base.ShowInfo();
        }
    }
}

