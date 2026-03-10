using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_23
{
    internal class Program
    {
        static int SumarDel1AlN(int n)
        {
            int sum = 0;
            for(int i = 0; i <= n; i++)
            {
                sum += i;
            }
            return sum;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("*********** SUMAR HASTA EL NUMERO INGRESADO ***********");
            Console.Write("INGRESE EL NUMERO: ");
            int num = int.Parse(Console.ReadLine());

            int suma = SumarDel1AlN(num);

            Console.WriteLine("EL TOTAL DE LA SUMA ES: " + suma);
        }
    }
}
