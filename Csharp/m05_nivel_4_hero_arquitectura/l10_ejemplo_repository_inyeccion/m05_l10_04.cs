using System;
using System.Collections.Generic;
using System.Linq;

public class ServicioTareas
{
    private readonly IRepositorioTareas _repo;

    public ServicioTareas(IRepositorioTareas repositorio) => _repo = repositorio;

    public Tarea Crear(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título no puede estar vacío");
        return _repo.Agregar(titulo.Trim());
    }

    public void Completar(int id)
    {
        var tarea = _repo.Obtener(id)
            ?? throw new KeyNotFoundException($"No existe la tarea {id}");
        tarea.Completada = true;
        _repo.Guardar(tarea);
    }

    public List<Tarea> Pendientes() => _repo.Listar().Where(t => !t.Completada).ToList();
}
