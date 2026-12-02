namespace Gestor;

public class ServicioTareas
{
    private readonly IRepositorioTareas _repo;
    private readonly Publicador _bus;

    public ServicioTareas(IRepositorioTareas repositorio, Publicador publicador)
    {
        _repo = repositorio;
        _bus = publicador;
    }

    public int Crear(Tarea tarea)
    {
        _repo.Guardar(tarea);
        _bus.Publicar($"Creada: {tarea.Titulo}");
        return tarea.Id!.Value;
    }

    private void Avanzar(int id, string accion)
    {
        var tarea = _repo.Obtener(id) ?? throw new KeyNotFoundException($"No existe la tarea {id}");
        var antes = tarea.EstadoActual.Nombre;
        if (accion == "iniciar") tarea.Iniciar(); else tarea.Completar();
        _repo.Guardar(tarea);
        _bus.Publicar($"{tarea.Titulo}: {antes} -> {tarea.EstadoActual.Nombre}");
    }

    public void Iniciar(int id) => Avanzar(id, "iniciar");

    public void Completar(int id) => Avanzar(id, "completar");

    public int Duplicar(int id)
    {
        var original = _repo.Obtener(id) ?? throw new KeyNotFoundException($"No existe la tarea {id}");
        var copia = original.Clonar();
        copia.Id = null;
        copia.Titulo += " (copia)";
        copia.EstadoActual = Estado.Pendiente;
        return Crear(copia);
    }

    public List<Tarea> Listar(IEstrategiaOrden? estrategia = null) =>
        (estrategia ?? new PorPrioridad()).Ordenar(_repo.Listar());

    public Grupo Agrupar(string titulo, IEnumerable<int> ids)
    {
        var grupo = new Grupo(titulo);
        foreach (var id in ids)
            grupo.Agregar(_repo.Obtener(id) ?? throw new KeyNotFoundException($"No existe la tarea {id}"));
        return grupo;
    }
}
