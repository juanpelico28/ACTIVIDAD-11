using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_25
{
    internal class Program
    {
        static bool EsPrimo(int n)
        {
            if (n <= 1)
            {
                return false;
            }
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
                
                
            }
            return true;
           
        }
        static void Main(string[] args)
        {
            Console.WriteLine("******* DETERMINAR SI ES PRIMO ***********");
            Console.Write("INGRESE UN NUMERO: ");
            int primo = int.Parse(Console.ReadLine());

            bool respuesta = EsPrimo(primo);

            if (respuesta)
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
