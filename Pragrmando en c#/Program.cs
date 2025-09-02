using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUMAR2NUMEROS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mostrar un mensaje 
            Console.WriteLine("Bienvenido a c#");
            //Pausar para mostrar resultados 
            Console.ReadKey();
            //--definir variables--
            int a, b, suma;

            //entrada de datos 
            //solicitando datos 
            Console.WriteLine("INGRESE EL PRIMER NUMERO ");
            //guardar los datos 
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("INGRESE EL SEGUNDO NUMERO ");
            //guardar los datos 
            b = Convert.ToInt32(Console.ReadLine());

            //--Proceso
            suma = a + b;
            //salida de datos 
            Console.WriteLine("la suma es :" + suma);
            Console.WriteLine($"la suma de {a} + {b} =  {suma}  ");

            //pausar para mostrar resultados 
            Console.ReadKey();
        }
    }
}
