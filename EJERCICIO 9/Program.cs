using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_9
{
    internal class Program
    {
        static void SumarMostrar(int a, int b)
        {
            int resultado = a + b;
            Console.WriteLine("\nLA SUMA DE LOS 2 NUMEROS INGRESADOS ES: " + resultado);
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL PRIMER NUMERO: ");
            int num = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL SEGUNDO NUMERO: ");
            int num2 = int.Parse(Console.ReadLine());

            SumarMostrar(num, num2);
        }
    }
}
