using HomeWorkSharp03;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public static class Task1
    {
        public static void Run()
        {
            Console.WriteLine("Треугольник");

            Console.Write("Введите сторону a: ");
            double triangleA = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону b: ");
            double triangleB = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону c: ");
            double triangleC = double.Parse(Console.ReadLine());

            Triangle triangle =
                new Triangle(triangleA, triangleB, triangleC);

            Console.WriteLine();


            Console.WriteLine("Квадрат");

            Console.Write("Введите сторону квадрата: ");
            double squareSide = double.Parse(Console.ReadLine());

            Square square = new Square(squareSide);

            Console.WriteLine();


            Console.WriteLine("Ромб");

            Console.Write("Введите сторону ромба: ");
            double rhombusSide = double.Parse(Console.ReadLine());

            Console.Write("Введите высоту ромба: ");
            double rhombusHeight = double.Parse(Console.ReadLine());

            Rhombus rhombus =
                new Rhombus(rhombusSide, rhombusHeight);

            Console.WriteLine();


            Console.WriteLine("Прямоугольник");

            Console.Write("Введите ширину: ");
            double rectangleWidth = double.Parse(Console.ReadLine());

            Console.Write("Введите высоту: ");
            double rectangleHeight = double.Parse(Console.ReadLine());

            Rectangle rectangle =
                new Rectangle(rectangleWidth, rectangleHeight);

            Console.WriteLine();


            Console.WriteLine("Параллелограмм");

            Console.Write("Введите сторону a: ");
            double parallelogramA = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону b: ");
            double parallelogramB = double.Parse(Console.ReadLine());

            Console.Write("Введите высоту: ");
            double parallelogramHeight =
                double.Parse(Console.ReadLine());

            Parallelogram parallelogram =
                new Parallelogram(
                    parallelogramA,
                    parallelogramB,
                    parallelogramHeight);

            Console.WriteLine();


            Console.WriteLine("Трапеция");

            Console.Write("Введите основание a: ");
            double trapezoidA = double.Parse(Console.ReadLine());

            Console.Write("Введите основание b: ");
            double trapezoidB = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону c: ");
            double trapezoidC = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону d: ");
            double trapezoidD = double.Parse(Console.ReadLine());

            Console.Write("Введите высоту: ");
            double trapezoidHeight =
                double.Parse(Console.ReadLine());

            Trapezoid trapezoid =
                new Trapezoid(
                    trapezoidA,
                    trapezoidB,
                    trapezoidC,
                    trapezoidD,
                    trapezoidHeight);

            Console.WriteLine();


            Console.WriteLine("Круг");

            Console.Write("Введите радиус круга: ");
            double circleRadius = double.Parse(Console.ReadLine());

            Circle circle = new Circle(circleRadius);

            Console.WriteLine();


            Console.WriteLine("Эллипс");

            Console.Write("Введите полуось a: ");
            double ellipseA = double.Parse(Console.ReadLine());

            Console.Write("Введите полуось b: ");
            double ellipseB = double.Parse(Console.ReadLine());

            Ellipse ellipse =
                new Ellipse(ellipseA, ellipseB);

            Console.WriteLine();


            GeometryFigure[] figures =
            {
                triangle,
                square,
                rhombus,
                rectangle,
                parallelogram,
                trapezoid,
                circle,
                ellipse
            };


            Console.WriteLine("\nИнформация о фигурах \n");

            foreach (GeometryFigure figure in figures)
            {
                figure.ShowInfo();
                Console.WriteLine("---------------------------");
            }



            Console.WriteLine("\nСоставная фигура\n");

            CompositeFigure compositeFigure =
                new CompositeFigure();

            foreach (GeometryFigure figure in figures)
            {
                compositeFigure.AddFigure(figure);
            }

            compositeFigure.ShowInfo();
        }
    }
}

