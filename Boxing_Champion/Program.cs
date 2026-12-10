using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace The_Champion_Boxing;
class Program
{
    class Boxeador {
        public static void Llenardatos()
        {
            Console.WriteLine("Ingrese el nombre del boxeador: ");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el peso del boxeador: ");
            double peso = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la altura del boxeador: ");
            double altura = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la edad del boxeador: ");
            int edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese la nacionalidad del boxeador: ");
            string nacionalidad = Console.ReadLine();
            MostrarDatos.Mostrar(nombre, peso, altura, edad, nacionalidad);
        }
        class MostrarDatos : Boxeador
        {
            public static void Mostrar(string nombre, double peso, double altura, int edad, string nacionalidad)
            {
                Console.WriteLine("El nombre del boxeador es: " + nombre);
                Console.WriteLine("El peso del boxeador es: " + peso);
                Console.WriteLine("La altura del boxeador es: " + altura);
                Console.WriteLine("La edad del boxeador es: " + edad);
                Console.WriteLine("La nacionalidad del boxeador es: " + nacionalidad);
            }

        }
    }

    static void Main(string[] args)
    {
       Boxeador.Llenardatos();
    }
}