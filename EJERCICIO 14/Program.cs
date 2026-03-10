using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_14
{
    internal class Program
    {
        static double Dividir(double a, double b)
        {
            return a / b;
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL NUMERO UNO: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("INGRESE EL NUMERO DOS: ");
            double num2 = double.Parse(Console.ReadLine());

            double resultado = Dividir(num1, num2);

            Console.WriteLine("\nEL RESULTADO DE LA DIVIDISION ES: " + resultado);
        }
    }
}
