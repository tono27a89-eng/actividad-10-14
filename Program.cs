using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace actividad_10_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cree un diccionario de ciudades y muestre solo las claves en una línea y luego solo los valores.");
            Dictionary<int, string> ciudades = new Dictionary<int, string>();
            int clave;
            string nombre;
            Console.WriteLine("ingrese la cantidad de ciudades que desea");
            int.TryParse(Console.ReadLine(), out int lim);
            for (int i = 0; i <lim; i++)
            {
                Console.WriteLine($"Ingrese codigo  NO.{i + 1} de {lim} ciudades");
                int.TryParse(Console.ReadLine(), out clave);
                if (ciudades.ContainsKey(clave))
                {
                    Console.WriteLine("valor ya ingresado ingrese otro");
                    i--;

                }
                else
                {
                    Console.WriteLine("ingrese nombre de la ciudad:");
                    nombre = Console.ReadLine();
                   ciudades.Add(clave, nombre);

                }

            }
            Console.WriteLine("codigos: ",string.Join("  ,", ciudades.Keys));
            Console.WriteLine("ciudades: "+string.Join("  ," , ciudades.Values));

        }
    }
}
