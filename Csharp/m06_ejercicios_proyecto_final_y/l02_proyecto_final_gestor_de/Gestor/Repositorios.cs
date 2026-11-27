using System.Text.Json;

namespace Gestor;

public interface IRepositorioTareas
{
    void Guardar(Tarea tarea);
    Tarea? Obtener(int id);
    void Eliminar(int id);
    List<Tarea> Listar();
}

public class RepositorioMemoria : IRepositorioTareas
{
    private readonly Dictionary<int, Tarea> _datos = new();
    private int _siguiente = 1;

    public void Guardar(Tarea tarea)
    {
        tarea.Id ??= _siguiente++;
        _datos[tarea.Id.Value] = tarea.Clonar();
    }

    public Tarea? Obtener(int id) => _datos.TryGetValue(id, out var t) ? t.Clonar() : null;

    public void Eliminar(int id) => _datos.Remove(id);

    public List<Tarea> Listar() => _datos.Values.OrderBy(t => t.Id).Select(t => t.Clonar()).ToList();
}

public class RepositorioArchivo : IRepositorioTareas
{
    public record Registro(int Id, string Titulo, int Prioridad, List<string> Etiquetas, string Estado);

    private readonly string _ruta;

    public RepositorioArchivo(string ruta) => _ruta = ruta;

    private Dictionary<int, Registro> Leer()
    {
        if (!File.Exists(_ruta)) return new Dictionary<int, Registro>();
        var lista = JsonSerializer.Deserialize<List<Registro>>(File.ReadAllText(_ruta)) ?? new List<Registro>();
        return lista.ToDictionary(r => r.Id);
    }

    private void Escribir(Dictionary<int, Registro> datos) =>
        File.WriteAllText(_ruta, JsonSerializer.Serialize(datos.Values.ToList()));

    private static Tarea ATarea(Registro r) =>
        new(r.Titulo, r.Prioridad, r.Etiquetas) { Id = r.Id, EstadoActual = Estado.Desde(r.Estado) };

    public void Guardar(Tarea tarea)
    {
        var datos = Leer();
        tarea.Id ??= datos.Count == 0 ? 1 : datos.Keys.Max() + 1;
        datos[tarea.Id.Value] = new Registro(
            tarea.Id.Value, tarea.Titulo, tarea.Prioridad,
            new List<string>(tarea.Etiquetas), tarea.EstadoActual.Nombre);
        Escribir(datos);
    }

    public Tarea? Obtener(int id) => Leer().TryGetValue(id, out var r) ? ATarea(r) : null;

    public void Eliminar(int id)
    {
        var datos = Leer();
        datos.Remove(id);
        Escribir(datos);
    }

    public List<Tarea> Listar() => Leer().Values.OrderBy(r => r.Id).Select(ATarea).ToList();
}
