using System;

namespace Norbit.Practice.Csharp.Gilyaev
{
    public class Task2
    {
        public static void PrintFigure(int N)
        {
            if (N % 2 == 0 || N <= 0)
            {
                Console.WriteLine("N должно быть положительным нечётным целым числом");
                return;
            }

            int halfFigure = N / 2;

            for (int i = 0; i <= halfFigure; i++)
            {
                for (int j = 0; j < halfFigure - i; j++)
                {
                    Console.Write(' ');
                }

                if (i == 0)
                {
                    Console.Write("X");
                }
                else
                {
                    Console.Write("X");
                    for (int j = 0; j < 2 * i - 1; j++)
                    {
                        Console.Write(' ');
                    }
                    Console.Write("X");
                }

                Console.WriteLine();
            }

            for (int i = halfFigure - 1; i >= 0; i--)
            {
                for (int j = 0; j < halfFigure - i; j++)
                {
                    Console.Write(' ');
                }

                if (i == 0)
                {
                    Console.Write("X");
                }
                else
                {
                    Console.Write("X");
                    for (int j = 0; j < 2 * i - 1; j++)
                    {
                        Console.Write(' ');
                    }
                    Console.Write("X");
                }

                Console.WriteLine();
            }
        }

        public static void Main()
        {
            PrintFigure(7);
        }
    }
}