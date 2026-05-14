using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp03
{
    public class People
    {
        private string name;
        private int age;

        public People(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Возраст: {age}");
        }
    }
}

