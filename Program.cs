using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ЗАДАНИЕ 3_ Напишите простой конвертер валют

namespace SimCod_MyConsole_TT3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ЗАДАНИЕ 3_ Напишите простой конвертер валют");
            
            double UsdToRub = 80.5;
            double RubToUsd = 1 / UsdToRub;          
            double EurToRub = 90.1;
            double RubToEur = 1 / EurToRub;
            double UsdX;
            double EurX;

            Console.WriteLine("Текущие крусы валют:");
            Console.WriteLine("USD = " + UsdToRub + " руб");
            Console.WriteLine("EUR = " + EurToRub + " руб");

            Console.WriteLine("Введите требуемое количество USD = ");
            UsdX = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите требуемое количество EUR = ");
            EurX = double.Parse(Console.ReadLine());
                      
            Console.WriteLine("Расчет покупки по курсу =");
            Console.WriteLine("Стоимость " + UsdX + "$ = " + UsdX * UsdToRub + " руб");
            Console.WriteLine("Стоимость " + EurX + "$ = " + EurX * EurToRub + " руб");

        }
    }
}
