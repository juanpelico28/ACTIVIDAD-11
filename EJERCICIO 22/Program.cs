using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_22
{
    internal class Program
    {
        static string Repetir(string texto, int veces)
        {
            string resultado = " ";
            for(int i = 0; i < veces; i++)
            {
                resultado += texto + "\n  ";
            }
            return resultado;
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL TEXTO: ");
            string texto = Console.ReadLine();
            Console.Write("INGRESE LAS VECES A REPÉTIR EL TEXTO: ");
            int veces = int.Parse(Console.ReadLine());

            string respuesta = Repetir(texto, veces);

            Console.WriteLine("\nDESPLIEGUE DE VECES REPETIDAS DEL TEXTO.");
            Console.WriteLine("\n " + respuesta);
        }
    }
}
