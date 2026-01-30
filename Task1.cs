using System;

namespace Norbit.Practice.Csharp.Gilyaev
{
    public class Task1
    {
        public static string ResultCalc(double initial_deposit, int years, double interest_rate)
        {
            double currentAmount = initial_deposit;
            string result = "";

            for (int i = 1; i <= years; i++)
            {
                currentAmount *= 1 + interest_rate / 100;
                result += $"Год {i}: {currentAmount:F2} руб.\n";
            }

            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            string result = Task1.ResultCalc(
                initial_deposit: 1000,
                years: 3,
                interest_rate: 10);
            Console.WriteLine(result);
        }
    }
}