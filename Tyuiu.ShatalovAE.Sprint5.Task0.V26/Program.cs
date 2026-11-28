using System;
using System.IO;
using Tyuiu.ShatalovAE.Sprint5.Task0.V26.Lib;

namespace Tyuiu.ShatalovAE.Sprint5.Task0.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 2;
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Шаталов А. Е. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись данных в текстовый файл                        *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #26                                                             *");
            Console.WriteLine("* Выполнил: Шаталов Алексей Евгеньевич | ПИНб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = 0.7x^3 + 1.52x^2, вычислить его значение при      *");
            Console.WriteLine("* x = 2, результат сохранить в текстовый файл OutPutFileTask0.txt и       *");
            Console.WriteLine("* вывести на консоль. Округлить до трех знаков после запятой.             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Значение: " + File.ReadAllText(res));
            Console.ReadKey();
        }
    }
}
