using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_12
{
    internal class Program
    {
        static int[] numeros = { 5, 10, 1, 3, 50, 7 };//variables de clases 
        static void Main(string[] args)
        {
            insertar();
            Console.WriteLine("desordenados");
            mostrar();
            Console.WriteLine("ordenados");
            ordenamientoBurbuja();
        }

        static void insertar()
         
                
        {
            Console.WriteLine("ingrese la cantidad de elementos a ingresar: ");
            int longitud = int.Parse(Console.ReadLine());  //longitud=10
            numeros = new int[longitud];
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine("INGRESA UN N°: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }
        }
        static void mostrar() { 
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine(numeros[i] + " - ");//5 - 10 - 1 - 3 - 50 - 7 
            }
        }

        static void ordenamientoBurbuja()
        {
            for (int i = 0; i < numeros.Length; i ++)//ejecutar segun la longitud
            {
                for (int j = 0; j < numeros.Length - 1; j++) //para realizar
                {         //5 - 20 - 1 - 30 - 50 - 7
                          //indice 0    1   2    3    4   5
                          //j=1[20]     j=2[1]
                    if (numeros[j] > numeros[j + 1])//(20>1) = true  
                    {
                        int silla = numeros[j];//silla=20
                        numeros[j] = numeros[j + 1];
                        numeros[j + 1] = silla;

                    }
                }
            }
            mostrar();
        }
    }
}
