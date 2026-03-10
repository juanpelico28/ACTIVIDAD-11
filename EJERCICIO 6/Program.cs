using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_6
{
    internal class Program
    {
        static void Saludar(string nombre)
        {
            Console.WriteLine("\nHOLA " + nombre);
        }
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL NOMBRE: ");
            string nombre = Console.ReadLine();

            Saludar(nombre);
        }
    }
}
