using System;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите задание (1-4):");
            string choice = Console.ReadLine();

            if (choice == "1")
                Task1();
            else if (choice == "2")
                Task2();
            else if (choice == "3")
                Task3();
            else if (choice == "4")
                Task4();
            else
                Console.WriteLine("Неверный выбор");
        }

        //1
        static void Task1()
        {
            Console.WriteLine("Введите A, B и C:");
            int A = Convert.ToInt32(Console.ReadLine());
            int B = Convert.ToInt32(Console.ReadLine());
            int C = Convert.ToInt32(Console.ReadLine());

            if (C > A || C > B)
                Console.WriteLine("Невозможно разместить квадрат");
            else
            {
                int squares = (A / C) * (B / C);
                int unusedArea = A * B - squares * C * C;
                Console.WriteLine($"Количество квадратов: {squares}");
                Console.WriteLine($"Площадь незанятой части: {unusedArea}");
            }
        }

        //2
        static void Task2()
        {
            Console.WriteLine("Введите процент P:");
            double P = Convert.ToDouble(Console.ReadLine());
            double deposit = 10000;
            int months = 0;

            while (deposit <= 11000)
            {
                deposit += deposit * (P / 100);
                months++;
            }

            Console.WriteLine($"Через {months} месяцев вклад превысит 11000 руб");
            Console.WriteLine($"Итоговый размер вклада: {deposit:F2}");
        }

        //3
        static void Task3()
        {
            Console.WriteLine("Введите A и B:");
            int A = Convert.ToInt32(Console.ReadLine());
            int B = Convert.ToInt32(Console.ReadLine());

            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }

        //4
        static void Task4()
        {
            Console.WriteLine("Введите число N:");
            int N = Convert.ToInt32(Console.ReadLine());
            int reversedNum = 0;

            while (N > 0)
            {
                reversedNum = reversedNum * 10 + N % 10;
                N /= 10;
            }

            Console.WriteLine($"Число, прочитанное справа налево: {reversedNum}");
        }
    }
}