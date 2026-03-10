using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_17
{
    internal class Program
    {
         static int Mayor(int a, int b)
        {
            if(a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL PRIMER NÚMERO: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL SEGUNDO NÚMERO: ");
            int num2 = int.Parse(Console.ReadLine());

            int resultado = Mayor(num1, num2);

            Console.WriteLine("\nEL MAYOR ES: "+resultado);

        }
    }
}
