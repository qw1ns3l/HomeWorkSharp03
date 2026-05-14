using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Student : People
    {
        private int course;
        private string groupNumber;

        public Student(string name, int age,
            int course, string groupNumber)
            : base(name, age)
        {
            this.course = course;
            this.groupNumber = groupNumber;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Студент:");
            base.ShowInfo();
            Console.WriteLine($"Курс: {course}");
            Console.WriteLine($"Группа: {groupNumber}");
        }
    }
}

