using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LADA_7
{
    class Student
    {
        public string name;
        public int age;
        public string group;
        public void PrintInfo()
        {
            Console.WriteLine($"Имя : {name}, " +
                $"Возраст : {age}, " +
                $"Группа : {group}");
        }
        public bool TsAdult()
        {
            return age >= 18;
        }

        //public Stydent() 
        //{
        //    Console.WriteLine("Создание объекта Студент");
        //    name = "Неизвестно";
        //    age = 18;
        //    group = "Неизвестно";
        //}



        public Student() { name = "Неизвестно"; age = 18; group = "Неизвестно"; }

        public Student(string yorName) { name = yorName; age = 18; group = "Неизвестно"; }

        public Student(string yorName, int yourAge) { name = yorName; age = yourAge; group = "Неизвестно"; }

        public Student(string yorName, int yourAge, string yourGroup) { name = yorName; age = yourAge; group = yourGroup; }

    }
}
