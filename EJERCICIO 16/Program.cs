using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_16
{
    internal class Program
    {
        static bool EsPositivo(int n)
        {
            return n > 0;

        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE UN NUMERO PARA VALIDAR SI ES POSITIVO: ");
            int num = int.Parse(Console.ReadLine());

            bool resultado = EsPositivo(num);

            if (resultado == true)
            {
                Console.Write("\nVERDADERO. ");
                Console.WriteLine("ES POSITIVO.");
            }
            else
            {
                Console.Write("\nFALSO. ");
                Console.WriteLine("ES NEGATIVO.");
            }

        }
    }
}
