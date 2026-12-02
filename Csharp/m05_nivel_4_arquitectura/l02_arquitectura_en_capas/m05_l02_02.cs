using System;
using System.Collections.Generic;

class RepositorioTareas // Capa de datos
{
    private readonly List<string> _tareas = new List<string>();

    public void Guardar(string titulo) => _tareas.Add(titulo);

    public List<string> Listar() => new List<string>(_tareas);
}

class ServicioTareas // Capa de negocio
{
    private readonly RepositorioTareas _repositorio;

    public ServicioTareas(RepositorioTareas repositorio)
    {
        _repositorio = repositorio;
    }

    public string Añadir(string titulo)
    {
        string limpio = titulo.Trim();
        if (limpio.Length == 0)
            throw new ArgumentException("El título no puede estar vacío");
        _repositorio.Guardar(limpio);
        return limpio;
    }

    public List<string> Todas() => _repositorio.Listar();
}

class ConsolaTareas // Capa de presentación
{
    private readonly ServicioTareas _servicio;

    public ConsolaTareas(ServicioTareas servicio)
    {
        _servicio = servicio;
    }

    public void Añadir(string texto)
    {
        try
        {
            Console.WriteLine($"Tarea añadida: {_servicio.Añadir(texto)}");
        }
        catch (ArgumentException error)
        {
            Console.WriteLine($"Error: {error.Message}");
        }
    }

    public void Mostrar()
    {
        int numero = 1;
        foreach (string titulo in _servicio.Todas())
            Console.WriteLine($"{numero++}. {titulo}");
    }
}

class Programa
{
    static void Main()
    {
        var consola = new ConsolaTareas(new ServicioTareas(new RepositorioTareas()));
        consola.Añadir("  Estudiar capas "); // Tarea añadida: Estudiar capas
        consola.Añadir("   ");                // Error: El título no puede estar vacío
        consola.Mostrar();                    // 1. Estudiar capas
    }
}
