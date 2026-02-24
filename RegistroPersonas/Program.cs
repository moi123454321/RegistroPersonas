namespace RegistroPersonas
{
    using System;
    using System.Collections.Generic;

    namespace RegistroPersonas
    {
        class Persona
        {
            public string Nombre { get; set; } = "" ;
            public int Edad { get; set; }
        }
        class Program
        {
            static void Main(string[] args)
            {
                int cantidad;
                while (true)
                {
                    Console.WriteLine("ingrese la cantidad de personas que desea registrar:");
                    if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 1) break;
                    Console.WriteLine("ingrese un numero que sea mayor a 1 por favor");
                }
                    List<Persona> personas = new List<Persona>();
                    for (int i = 0; i < cantidad; i++)
                    {
                        Console.WriteLine($"\nPersona #{i + 1}");
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();
                        int edad;
                        while (true)
                        {
                            Console.Write("Edad: ");
                            if (int.TryParse(Console.ReadLine(), out edad) && edad >= 0)break;
                            Console.WriteLine("Edad invalida.");
                        }
                        personas.Add(new Persona { Nombre = nombre, Edad = edad });
                    }
                    Console.WriteLine("\nLista general:");
                    foreach (var p in personas)
                    {
                        Console.WriteLine($"{p.Nombre},{p.Edad} años");
                    }
                    List<Persona> mayores = new List<Persona>();
                    List<Persona> menores = new List<Persona>();
                    foreach (var p in personas)
                    {
                        if (p.Edad >= 18)
                            mayores.Add(p);
                        else
                            menores.Add(p);
                    }
                    if (mayores.Count > 0)
                    {
                        Console.WriteLine("\nMayores de edad: ");
                        foreach (var p in mayores)
                            Console.WriteLine($"{p.Nombre},{p.Edad}años");
                    }
                    if (menores.Count > 0)
                    {
                        Console.WriteLine("\nMenores de edad:");
                        foreach (var p in menores) 
                            Console.WriteLine($"{p.Nombre},{p.Edad} años");
                    }
            }
        }
    }
}
