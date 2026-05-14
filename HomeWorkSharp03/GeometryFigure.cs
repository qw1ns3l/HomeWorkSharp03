using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public abstract class GeometryFigure
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Площадь: {Math.Round(GetArea(), 2)}");
            Console.WriteLine($"Периметр: {Math.Round(GetPerimeter(), 2)}");
        }
    }
}

