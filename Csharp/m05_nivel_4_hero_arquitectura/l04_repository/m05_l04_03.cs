using System;
using System.Collections.Generic;
using System.Linq;

public class ServicioTareas
{
    private readonly IRepositorioTareas _repo;

    public ServicioTareas(IRepositorioTareas repositorio) => _repo = repositorio;

    public void Crear(int id, string titulo)
    {
        if (string.IsNullOrEmpty(titulo))
            throw new ArgumentException("El título es obligatorio");
        _repo.Agregar(new Tarea(id, titulo));
    }

    public void Completar(int id)
    {
        var tarea = _repo.Obtener(id)
            ?? throw new KeyNotFoundException($"No existe la tarea {id}");
        tarea.Hecha = true;
    }

    public IEnumerable<Tarea> Pendientes() => _repo.Listar().Where(t => !t.Hecha);
}

public static class Programa
{
    public static void Main()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        servicio.Crear(1, "Estudiar");
        servicio.Crear(2, "Practicar");
        servicio.Completar(1);
        Console.WriteLine(string.Join(",", servicio.Pendientes().Select(t => t.Titulo))); // Practicar
    }
}
