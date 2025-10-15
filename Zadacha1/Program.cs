
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("x=");
            double x = double.Parse(Console.ReadLine());
            Console.Write("n=");
            int n = int.Parse(Console.ReadLine());
            double answer = SumPow(x, n);
            Console.WriteLine(answer);
        }
        static double SumPow(double x, int n)
        {
            if (n == 0)
                return 1; 
            else
                return Math.Pow(x, n) + SumPow(x, n - 1); 
        }
    }
}
