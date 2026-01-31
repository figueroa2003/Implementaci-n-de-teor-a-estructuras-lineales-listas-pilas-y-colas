
using System;
using System.Collections.Generic;

namespace AsignacionAsientos
{
    class Persona
    {
        public string Nombre { get; set; }

        public Persona(string nombre)
        {
            Nombre = nombre;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Queue<Persona> cola = new Queue<Persona>();
            int totalAsientos = 30;

            Console.WriteLine("=== REGISTRO DE PERSONAS ===");
            for (int i = 1; i <= totalAsientos; i++)
            {
                cola.Enqueue(new Persona($"Persona {i}"));
            }

            Console.WriteLine("\n=== ASIGNACIÓN DE ASIENTOS ===");
            int numeroAsiento = 1;

            while (cola.Count > 0)
            {
                Persona persona = cola.Dequeue();
                Console.WriteLine($"Asiento {numeroAsiento}: {persona.Nombre}");
                numeroAsiento++;
            }

            Console.WriteLine("\nProceso finalizado.");
            Console.ReadKey();
        }
    }
}
