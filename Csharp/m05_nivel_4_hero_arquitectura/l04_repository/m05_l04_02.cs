using System;
using System.Collections.Generic;
using System.Linq;

public class Tarea
{
    public int Id { get; }
    public string Titulo { get; }
    public bool Hecha { get; set; }

    public Tarea(int id, string titulo)
    {
        Id = id;
        Titulo = titulo;
    }
}

public interface IRepositorioTareas
{
    void Agregar(Tarea tarea);
    Tarea? Obtener(int id);
    IReadOnlyList<Tarea> Listar();
    void Eliminar(int id);
}

public class RepositorioMemoria : IRepositorioTareas
{
    private readonly Dictionary<int, Tarea> _tareas = new();

    public void Agregar(Tarea tarea) => _tareas[tarea.Id] = tarea;

    public Tarea? Obtener(int id) => _tareas.TryGetValue(id, out var t) ? t : null;

    public IReadOnlyList<Tarea> Listar() => _tareas.Values.ToList();

    public void Eliminar(int id) => _tareas.Remove(id);
}

public static class Programa
{
    public static void Main()
    {
        var repo = new RepositorioMemoria();
        repo.Agregar(new Tarea(1, "Estudiar"));
        Console.WriteLine(repo.Obtener(1)!.Titulo); // Estudiar
        Console.WriteLine(repo.Listar().Count);     // 1
        Console.WriteLine(repo.Obtener(99) is null); // True
    }
}
