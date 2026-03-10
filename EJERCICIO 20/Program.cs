using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_20
{
    internal class Program
    {
        static int ContarLetras (string texto)
        {
            return texto.Length;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("********** CONTADOR DE LETRAS POR TEXTO ***********");
            Console.Write("\nINGRESE EL TEXTO: ");
            string texto = Console.ReadLine();

            int respuesta = ContarLetras (texto);

            Console.WriteLine("\nLA CANTIDAD DE LETRAS ES: " + respuesta);
        }
    }
}
