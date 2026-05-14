using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Rectangle : GeometryFigure
    {
        private double width;
        private double height;

        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        public override double GetArea()
        {
            return width * height;
        }

        public override double GetPerimeter()
        {
            return 2 * (width + height);
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Прямоугольник");
            base.ShowInfo();
        }
    }
}

