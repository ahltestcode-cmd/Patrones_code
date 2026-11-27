namespace Gestor;

public interface IComando
{
    void Ejecutar();
    void Deshacer();
}

public class ComandoCrear : IComando
{
    private readonly IRepositorioTareas _repo;
    private readonly Publicador _bus;
    private readonly Tarea _tarea;

    public ComandoCrear(IRepositorioTareas repositorio, Publicador publicador, Tarea tarea)
    {
        _repo = repositorio;
        _bus = publicador;
        _tarea = tarea;
    }

    public void Ejecutar()
    {
        _repo.Guardar(_tarea);
        _bus.Publicar($"Creada: {_tarea.Titulo}");
    }

    public void Deshacer()
    {
        _repo.Eliminar(_tarea.Id!.Value);
        _bus.Publicar($"Deshecha creación: {_tarea.Titulo}");
    }
}

public class ComandoAvanzar : IComando
{
    private readonly IRepositorioTareas _repo;
    private readonly Publicador _bus;
    private readonly int _id;
    private readonly string _accion;
    private Estado? _antes;

    public ComandoAvanzar(IRepositorioTareas repositorio, Publicador publicador, int id, string accion)
    {
        _repo = repositorio;
        _bus = publicador;
        _id = id;
        _accion = accion;
    }

    public void Ejecutar()
    {
        var tarea = _repo.Obtener(_id) ?? throw new KeyNotFoundException($"No existe la tarea {_id}");
        _antes = tarea.EstadoActual;
        if (_accion == "iniciar") tarea.Iniciar(); else tarea.Completar();
        _repo.Guardar(tarea);
        _bus.Publicar($"{tarea.Titulo}: {_antes.Nombre} -> {tarea.EstadoActual.Nombre}");
    }

    public void Deshacer()
    {
        var tarea = _repo.Obtener(_id)!;
        tarea.EstadoActual = _antes!;
        _repo.Guardar(tarea);
        _bus.Publicar($"Revertida: {tarea.Titulo} vuelve a {_antes!.Nombre}");
    }
}
