using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_8
{
    internal class Program
    {
        static void MostrarCuadrado(int n)
        {
            int resultado = n * n;
            Console.WriteLine("\n EL CUADRADO DE " + n + " ES: " + resultado);
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE UN NUMERO: ");
            int numero = int.Parse(Console.ReadLine());

            MostrarCuadrado(numero);
        }
    }
}
