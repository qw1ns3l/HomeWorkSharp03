using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Trapezoid : GeometryFigure
    {
        private double a;
        private double b;
        private double c;
        private double d;
        private double height;

        public Trapezoid(double a, double b,
            double c, double d, double height)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.height = height;
        }

        public override double GetArea()
        {
            return ((a + b) / 2) * height;
        }

        public override double GetPerimeter()
        {
            return a + b + c + d;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Трапеция");
            base.ShowInfo();
        }
    }
}

