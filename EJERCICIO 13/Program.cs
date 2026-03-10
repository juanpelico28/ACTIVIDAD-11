using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_13
{
    internal class Program
    {
        static int Multiplicar(int a,int b)
        {
            return a * b;
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL NUMERO UNO: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("INGRESE EL NUMERO DOS: ");
            int num2 = int.Parse(Console.ReadLine());

            int resultado = Multiplicar(num1, num2);

            Console.WriteLine("\nEL RESULTADO DE LA MULTIPLICACION ES: " + resultado);

        }
    }
}
