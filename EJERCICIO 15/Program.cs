using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_15
{
    internal class Program
    {
        static bool EsPar(int n)
        {
            return n % 2 == 0;
           
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE UN NUMERO PARA VALIDAR SI ES PAR: ");
            int num = int.Parse(Console.ReadLine());

            bool resultado = EsPar(num);
            if (resultado == true)
            {
                Console.WriteLine("\nVERDADERO.");
            }
            else
            {
                Console.WriteLine("\nFALSO.");
            }
           
        }
    }
}
