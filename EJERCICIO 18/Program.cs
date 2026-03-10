using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_18
{
    internal class Program
    {
        static int MenorDeTres(int a, int b, int c)
        {
            if (a < b && a < c)
            {
                return a;
            }
            else if (b < a && b < c)
            {
                return b;
            }
            else
            {
                return c;
            }
        }
        static void Main(string[] args)
        {

            Console.Write("INGRESE EL PRIMER NÚMERO: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL SEGUNDO NÚMERO: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL TERCER NÚMERO: ");
            int num3 = int.Parse(Console.ReadLine());

            int resultado = MenorDeTres(num1, num2,num3);

            Console.WriteLine("\nEL MENOR ES: " + resultado);
        }
    }
}
