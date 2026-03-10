using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_19
{
    internal class Program
    {
        static int EsMultiplo(int n, int m)
        {
            if(m % n == 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("++++++ DETERMINAR SI ES MULTIPLO ++++++++ ");
            Console.Write("\nINGRESE EL PRIMER NÚMERO: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL SEGUNDO NÚMERO: ");
            int num2 = int.Parse(Console.ReadLine());

            int multiplo = EsMultiplo(num1, num2);

            if (multiplo == 1)
            {
                Console.WriteLine("VERDADERO.");
            }
            else
            {
                Console.WriteLine("FALSO");
            }

        }
    }
}
