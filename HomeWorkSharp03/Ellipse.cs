using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Ellipse : GeometryFigure
    {
        private double a;
        private double b;

        public Ellipse(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public override double GetArea()
        {
            return Math.PI * a * b;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Math.Sqrt((a * a + b * b) / 2);
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Эллипс");
            base.ShowInfo();
        }
    }
}
