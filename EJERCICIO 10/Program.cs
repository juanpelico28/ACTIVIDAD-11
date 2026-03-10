using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_10
{
    internal class Program
    {
        static void ImprimirRepetido(string texto, int veces)
        {
            Console.WriteLine();
            for(int i = 0; i < veces; i++)
            {
                Console.WriteLine(texto);

            }

        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL TEXTO: ");
            string texto = Console.ReadLine();
            Console.Write("CUANTAS VECES DESEA REPETIR EL TEXTO:");
            int veces = int.Parse(Console.ReadLine());

            ImprimirRepetido(texto, veces);
        }
    }
}
