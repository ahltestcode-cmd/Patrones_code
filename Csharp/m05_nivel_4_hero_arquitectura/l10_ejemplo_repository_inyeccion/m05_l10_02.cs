using System.Collections.Generic;
using System.Linq;

public class RepositorioMemoria : IRepositorioTareas
{
    private readonly Dictionary<int, Tarea> _tareas = new();
    private int _siguienteId = 1;

    public Tarea Agregar(string titulo)
    {
        var tarea = new Tarea { Id = _siguienteId++, Titulo = titulo };
        _tareas[tarea.Id] = tarea.Copiar();
        return tarea;
    }

    public Tarea? Obtener(int id) =>
        _tareas.TryGetValue(id, out var t) ? t.Copiar() : null;

    public List<Tarea> Listar() => _tareas.Values.Select(t => t.Copiar()).ToList();

    public void Guardar(Tarea tarea) => _tareas[tarea.Id] = tarea.Copiar();
}
