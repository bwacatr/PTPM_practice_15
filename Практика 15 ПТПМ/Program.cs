using System;

namespace Практика_15_ПТПМ
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {

            
                for (int i = 0; i < 4; i++)
                {
                    Console.WriteLine();
                    Console.WriteLine("Введите имя");
                    Sportsman sportsman = new Sportsman();
                    sportsman.Name = Console.ReadLine();

                    Console.WriteLine("Введите фамилию");
                    sportsman.Surname = Console.ReadLine();

                    Console.WriteLine("Введите отчество");
                    sportsman.Patronymic = Console.ReadLine();

                    
                    do
                    {
                        Console.WriteLine("Введите возраст целым числом");
                        sportsman.Age = int.Parse(Console.ReadLine());
                    }
                    while (sportsman.Age < 0);

                    Console.WriteLine("Введите пол");
                    sportsman.Sex = Console.ReadLine();

                    do
                    {
                        Console.WriteLine("Введите рост в метрах");
                        sportsman.Height = double.Parse(Console.ReadLine());
                    }
                    while (sportsman.Height < 0 || sportsman.Height > 3);

                    do
                    {
                        Console.WriteLine("Введите вес в кг");
                        sportsman.Weight = double.Parse(Console.ReadLine());
                    }
                    while (sportsman.Weight < 0);

                    Console.WriteLine("Введите вид спорта спортсмена");
                    sportsman.Sport = Console.ReadLine();

                    sportsman.Info();

                    sportsman.BodyMassIndex();

                    Console.WriteLine("Идеальный вес: "+sportsman.PerfectWeight() + " кг");

                    Sportsman.sportsmenList.Add(sportsman);
                }

                Console.WriteLine($"Средний вес спортсменов: {Sportsman.AverageWeight()} кг");

                Console.WriteLine("Нажмите любую кнопку");
                Console.ReadKey();

                Sportsman.ListInfo();
                Console.ReadKey();


            }
            catch
            {

                Console.WriteLine("Неверный тип данных");
            }
        }
    }
}
