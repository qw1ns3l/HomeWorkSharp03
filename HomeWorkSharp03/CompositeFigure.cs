using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class CompositeFigure : GeometryFigure
    {
        private List<GeometryFigure> figures =
            new List<GeometryFigure>();

        public void AddFigure(GeometryFigure figure)
        {
            figures.Add(figure);
        }

        public override double GetArea()
        {
            double sum = 0;

            foreach (GeometryFigure figure in figures)
            {
                sum += figure.GetArea();
            }

            return sum;
        }

        public override double GetPerimeter()
        {
            double sum = 0;

            foreach (GeometryFigure figure in figures)
            {
                sum += figure.GetPerimeter();
            }

            return sum;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Составная фигура");
            Console.WriteLine($"Количество фигур: {figures.Count}");
            Console.WriteLine($"Общая площадь: {Math.Round(GetArea(), 2)}");
            Console.WriteLine($"Общий периметр: {Math.Round(GetPerimeter(), 2)}");
        }
    }
}

