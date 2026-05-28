using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class operaciones
    {

        public void Suma()
        {
            Console.WriteLine("Ingrese los numeros a sumar: ");
            int numero1 = int.Parse(Console.ReadLine());
            int numero2 = int.Parse(Console.ReadLine());


            int suma = numero1 + numero2;

            Console.WriteLine(suma);
        }
        public void Resta()
        {
            Console.WriteLine(" ingrese los numero a restar: ");
            int num1 = int.Parse(Console.ReadLine());
            int num2 = int.Parse(Console.ReadLine());

            int resta = num1 - num2;
            Console.WriteLine(resta);
            Console.WriteLine("el resultado es: " + resta);

        }
    }
}

