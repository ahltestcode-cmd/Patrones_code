namespace Ejercicios;

public record Tarea(int Id, string Titulo, bool Hecha = false);

public interface IRepositorioTareas
{
    void Guardar(Tarea tarea);
    Tarea? Obtener(int id);
    IReadOnlyList<Tarea> Listar();
}

public class RepositorioMemoria : IRepositorioTareas
{
    private readonly Dictionary<int, Tarea> _datos = new();

    public void Guardar(Tarea tarea) => _datos[tarea.Id] = tarea;

    public Tarea? Obtener(int id) => _datos.TryGetValue(id, out var tarea) ? tarea : null;

    public IReadOnlyList<Tarea> Listar() => _datos.Values.OrderBy(t => t.Id).ToList();
}

public class ServicioTareas
{
    private readonly IRepositorioTareas _repositorio;

    public ServicioTareas(IRepositorioTareas repositorio)
    {
        _repositorio = repositorio;
    }

    public Tarea Crear(string titulo)
    {
        var tarea = new Tarea(_repositorio.Listar().Count + 1, titulo);
        _repositorio.Guardar(tarea);
        return tarea;
    }

    public void Completar(int id)
    {
        var tarea = _repositorio.Obtener(id);
        if (tarea == null)
        {
            throw new KeyNotFoundException($"No existe la tarea {id}");
        }
        _repositorio.Guardar(tarea with { Hecha = true });
    }

    public IReadOnlyList<Tarea> Pendientes() => _repositorio.Listar().Where(t => !t.Hecha).ToList();
}
