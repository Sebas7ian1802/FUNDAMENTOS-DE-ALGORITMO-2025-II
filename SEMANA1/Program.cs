using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer1();
            Console.ReadKey(); //Detenimiento de consola
        }
        static void ejer1()
        {
            string nombre, carrera;
            Console.Write("Ingrese su nombre: ");
            //No necesita realline xq es string
            nombre = Console.ReadLine();
            Console.Write("Ingrese su carrera: ");
            carrera = Console.ReadLine();

            //concaternar por interpolacion
            Console.WriteLine($"\n{nombre}, bienevnidos al curso " +
                $"de fundamentos de algortimos de la carrera {carrera}");
        }
        static void ejer2()
        {

        }
        static void ejer3()
        {

        }
        static void ejer4()
        {

        }
        static void ejer5()
        {

        }
        static void ejer6()
        {

        }
    }

}
