using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практика_15_ПТПМ
{
    class Sportsman
    {
        static public List<Sportsman> sportsmenList = new List<Sportsman>();

        private string name;
        private string surname;
        private string patronymic;
        private int age;
        private string sex;
        private double height;
        private double weight;
        private string sport;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        public string Patronymic
        {
            get { return patronymic; }
            set { patronymic = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public string Sex
        {
            get { return sex; }
            set { sex = value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public string Sport
        {
            get { return sport; }
            set { sport = value; }
        }

        public void Info()
        {
            Console.WriteLine();
            Console.WriteLine($"Информация о {Surname} {Name} {Patronymic}");
            Console.WriteLine($"Возраст: {Age}\n" +
                $"Пол: {Sex}\n" +
                $"Высота: {Height} м\n" +
                $"Вес: {Weight} кг\n" +
                $"Вид спорта: {Sport}");
            Console.WriteLine();
        }

        static public void ListInfo()
        {
            foreach (var item in sportsmenList)
            {
                Console.WriteLine();
                Console.WriteLine($"Информация о {item.Surname} {item.Name} {item.Patronymic}");
                Console.WriteLine($"Возраст: {item.Age}\n" +
                    $"Пол: {item.Sex}\n" +
                    $"Высота: {item.Height} м\n" +
                    $"Вес: {item.Weight} кг\n" +
                    $"Вид спорта: {item.Sport}");
                Console.WriteLine();
            }
        }

        public void BodyMassIndex()
        {
            double BMI = this.Weight / (this.Height * this.Height);

            if (BMI >= 18.5 && BMI <= 24.9)
            {
                Console.WriteLine($"Индекс массы тела: {BMI}\n" +
                    $"Норма");
            }
            else if (BMI < 18.5)
            {
                Console.WriteLine($"Индекс массы тела: {BMI}\n" +
                    $"Следует набрать вес");
            }
            else
            {
                Console.WriteLine($"Индекс массы тела: {BMI}\n" +
                    $"Следует сбросить вес");
            }

           
        }

        public double PerfectWeight()
        {
            if (this.Sex == "женский")
            {
                double perfectWeight = (this.Height * 100) * 0.624 - 48.9;
                return perfectWeight;

            }
            else
            {
                double perfectWeight = (this.Height * 100) * 0.713 - 58;
                return perfectWeight;

            }
        }

        static public double AverageWeight()
        {
            double weight = 0;
            foreach (var item in sportsmenList)
            {
                weight += item.Weight;
            }

            return weight / sportsmenList.Count();
        }

    }
}
