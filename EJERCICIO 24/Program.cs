using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_24
{
    internal class Program
    {
        static int Factorial(int n)
        {
            int fac = 1;
            int facto;
            for (int i = 1; i <= n; i++)
            {
                facto = fac * i;
                fac = facto;
            }
            return fac;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("CALCULO DE FACTORIAL: ");
            Console.Write("INGRESE UN NÚMERO: ");
            int n = int.Parse(Console.ReadLine());

            int resultado = Factorial(n);

            Console.WriteLine("EL FACTORIAL DE " + n + " ES: "+ resultado);
        }
    }
}
