using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Square : GeometryFigure
    {
        private double side;

        public Square(double side)
        {
            this.side = side;
        }

        public override double GetArea()
        {
            return side * side;
        }

        public override double GetPerimeter()
        {
            return side * 4;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Квадрат");
            base.ShowInfo();
        }
    }
}

