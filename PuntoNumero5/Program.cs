using System.IO;
using System;
using System.Collections.Generic;
// See https://aka.ms/new-console-template for more information

    internal class Program
    {
        static void Main()
        {
            List<string> Alumnos = new List<string>();

            Console.WriteLine("¿Cuántos Alumnos tienes?");
            int cantidad = int.Parse(Console.ReadLine());

            // El usuario ingresa números en tiempo de ejecución
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"Ingresa el nombre del Alumno {i + 1}: ");
                string alumnos = Console.ReadLine();

            // Se agrega dinámicamente a la lista
            Alumnos.Add(alumnos);
            }

            Console.WriteLine("\nTus alumnos son:");
            foreach (string n in Alumnos)
            {
                Console.WriteLine(n);
            }
      
            // Console.ReadKey();
        }
    }
