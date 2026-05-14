using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public static class Task2
    {
        public static void Run()
        {
            Console.Write("Введите имя студента: ");
            string studentName = Console.ReadLine();

            Console.Write("Введите возраст студента: ");
            int studentAge = int.Parse(Console.ReadLine());

            Console.Write("Введите курс: ");
            int course = int.Parse(Console.ReadLine());

            Console.Write("Введите номер группы: ");
            string group = Console.ReadLine();

            Student student = new Student(
                studentName,
                studentAge,
                course,
                group);

            Console.WriteLine();

            Console.Write("Введите имя преподавателя: ");
            string teacherName = Console.ReadLine();

            Console.Write("Введите возраст преподавателя: ");
            int teacherAge = int.Parse(Console.ReadLine());

            Console.Write("Введите стаж: ");
            int experience = int.Parse(Console.ReadLine());

            Console.Write("Введите уровень квалификации (1 или 2): ");
            int qualification = int.Parse(Console.ReadLine());

            Teacher teacher = new Teacher(
                teacherName,
                teacherAge,
                experience,
                qualification);

            Console.WriteLine("\nИнформация:\n");

            student.ShowInfo();

            Console.WriteLine("------------------");

            teacher.ShowInfo();
        }
    }
}

