namespace Gestor;

public class Publicador
{
    private readonly List<Action<string>> _suscriptores = new();

    public void Suscribir(Action<string> funcion) => _suscriptores.Add(funcion);

    public void Publicar(string mensaje)
    {
        foreach (var funcion in _suscriptores) funcion(mensaje);
    }
}

public interface IEstrategiaOrden
{
    List<Tarea> Ordenar(IEnumerable<Tarea> tareas);
}

public class PorPrioridad : IEstrategiaOrden
{
    public List<Tarea> Ordenar(IEnumerable<Tarea> tareas) =>
        tareas.OrderBy(t => t.Prioridad).ThenBy(t => t.Id).ToList();
}

public class PorTitulo : IEstrategiaOrden
{
    public List<Tarea> Ordenar(IEnumerable<Tarea> tareas) =>
        tareas.OrderBy(t => t.Titulo, StringComparer.OrdinalIgnoreCase).ToList();
}
