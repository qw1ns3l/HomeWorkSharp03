using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class Teacher : People
    {
        private int experience;
        private int qualification;

        public Teacher(string name, int age,
            int experience, int qualification)
            : base(name, age)
        {
            this.experience = experience;
            this.qualification = qualification;
        }

        public double CalculateSalary()
        {
            const double MROT = 15000;

            return MROT + (experience * 500) +
                    (qualification * 900);
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Преподаватель:");
            base.ShowInfo();
            Console.WriteLine($"Стаж: {experience}");
            Console.WriteLine($"Уровень квалификации: {qualification}");
            Console.WriteLine($"Зарплата: {CalculateSalary()}");
        }
    }
}

