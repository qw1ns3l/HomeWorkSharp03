using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Rhombus : GeometryFigure
    {
        private double side;
        private double height;

        public Rhombus(double side, double height)
        {
            this.side = side;
            this.height = height;
        }

        public override double GetArea()
        {
            return side * height;
        }

        public override double GetPerimeter()
        {
            return side * 4;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Ромб");
            base.ShowInfo();
        }
    }
}

