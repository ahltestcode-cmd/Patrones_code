using System;
using System.Collections.Generic;

class Programa
{
    static List<string> listaTareas = new List<string>();

    static void AñadirTareaEnConsola(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            Console.WriteLine("Error: el título no puede estar vacío");
            return;
        }
        listaTareas.Add(titulo.Trim());
        Console.WriteLine($"Tarea añadida: {titulo.Trim()}");
    }

    static void Main()
    {
        AñadirTareaEnConsola("  Estudiar capas "); // Tarea añadida: Estudiar capas
        AñadirTareaEnConsola("   ");                // Error: el título no puede estar vacío
    }
}
