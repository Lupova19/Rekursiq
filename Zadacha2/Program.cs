using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("x=");
            double x = double.Parse(Console.ReadLine());
            Console.Write("n=");
            int n = int.Parse(Console.ReadLine());

            double answer = ObratnaSum(x, n);
            Console.WriteLine(answer);
        }
        static double ObratnaSum(double x, int n)
        {
            if (n == 0)
                return 1; 
            else
                return 1 / Math.Pow(x, n) + ObratnaSum(x, n - 1);
        }
    }
}
