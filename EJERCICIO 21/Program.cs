using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_21
{
    internal class Program
    {
        static int ContarVocales(string texto)
        {
            int contador = 0;
            for (int i = 0; i < texto.Length; i++)
            {
                if(texto[i] == 'a' || texto[i] == 'e' || texto[i] == 'i' || texto[i] == 'o' || texto[i] == 'u')
                {

                    contador++;
                }
            }
            return contador;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("********** CONTADOR DE VOCALES  ***********");
            Console.Write("\nINGRESE EL TEXTO: ");
            string texto = Console.ReadLine();

            int respuesta = ContarVocales(texto);

            Console.WriteLine("\nLA CANTIDAD DE VOCALES ES: " + respuesta);
        }
    }
}
