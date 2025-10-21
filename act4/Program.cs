using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act4
{
    internal class Program
    {
        private static Boolean EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(numero); i++)
            {
                if (numero % i == 0) return false;
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Escribe un número para saber si es primo o no");
            int numero = int.Parse(Console.ReadLine());
            bool esPrimo = EsPrimo(numero);
            if (esPrimo)
            {
                Console.WriteLine("El número " + numero + " es primo.");
            }
            else
            {
                Console.WriteLine("El número " + numero + " no es primo.");
            }

        }
    }
}
