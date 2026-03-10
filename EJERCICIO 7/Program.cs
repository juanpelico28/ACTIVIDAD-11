using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_7
{
    internal class Program
    {
        static void MostrarDoble(int n)
        {
            int resultado = n * 2;
            Console.WriteLine("\nEL DOBLE DE " + n + " ES: " + resultado);

        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL NUMERO: ");
            int numero = int.Parse(Console.ReadLine());

            MostrarDoble(numero);
        }
    }
}
