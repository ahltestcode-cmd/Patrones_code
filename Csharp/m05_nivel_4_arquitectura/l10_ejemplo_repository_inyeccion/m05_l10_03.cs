using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class RepositorioArchivo : IRepositorioTareas
{
    private readonly string _ruta;

    public RepositorioArchivo(string ruta) => _ruta = ruta;

    private List<Tarea> Leer() =>
        File.Exists(_ruta)
            ? JsonSerializer.Deserialize<List<Tarea>>(File.ReadAllText(_ruta)) ?? new List<Tarea>()
            : new List<Tarea>();

    private void Escribir(List<Tarea> tareas) =>
        File.WriteAllText(_ruta, JsonSerializer.Serialize(tareas));

    public Tarea Agregar(string titulo)
    {
        var tareas = Leer();
        var tarea = new Tarea { Id = tareas.Select(t => t.Id).DefaultIfEmpty(0).Max() + 1, Titulo = titulo };
        tareas.Add(tarea);
        Escribir(tareas);
        return tarea;
    }

    public Tarea? Obtener(int id) => Leer().FirstOrDefault(t => t.Id == id);

    public List<Tarea> Listar() => Leer();

    public void Guardar(Tarea tarea)
    {
        var tareas = Leer().Select(t => t.Id == tarea.Id ? tarea : t).ToList();
        Escribir(tareas);
    }
}
