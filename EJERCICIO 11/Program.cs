using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_11
{
    internal class Program
    {
        static int Sumar(int a, int b)
        {
            int resultado = a + b;
            return resultado;

        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL PRIMER NUMERO: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL SEGUNDO NUMERO: ");
            int num2 = int.Parse(Console.ReadLine());
            int resultado= Sumar(num1, num2);
            Console.Write("\nEL RESULTADO DE LOS 2 NUMEROS ES: " + resultado);
            Console.WriteLine();
            
        }
    }
}
