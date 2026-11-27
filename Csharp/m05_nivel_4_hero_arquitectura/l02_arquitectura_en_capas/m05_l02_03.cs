using System;
using System.Collections.Generic;

interface IRepositorio // contrato que usa el negocio
{
    void Guardar(string titulo);
    List<string> Listar();
}

class RepositorioMemoria : IRepositorio
{
    private readonly List<string> _tareas = new List<string>();

    public void Guardar(string titulo) => _tareas.Add(titulo);

    public List<string> Listar() => new List<string>(_tareas);
}

class ServicioTareas
{
    private readonly IRepositorio _repositorio;

    public ServicioTareas(IRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public void Añadir(string titulo)
    {
        string limpio = titulo.Trim();
        if (limpio.Length == 0)
            throw new ArgumentException("El título no puede estar vacío");
        _repositorio.Guardar(limpio);
    }
}

class Programa
{
    static void Main()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        servicio.Añadir("Leer");
        Console.WriteLine("Servicio listo"); // Servicio listo
    }
}
