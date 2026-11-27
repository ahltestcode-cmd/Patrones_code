namespace Gestor;

public class ServicioTareas
{
    private readonly IRepositorioTareas _repo;
    private readonly Publicador _bus;
    private readonly Stack<IComando> _deshacer = new();
    private readonly Stack<IComando> _rehacer = new();

    public ServicioTareas(IRepositorioTareas repositorio, Publicador publicador)
    {
        _repo = repositorio;
        _bus = publicador;
    }

    private void Ejecutar(IComando comando)
    {
        comando.Ejecutar();
        _deshacer.Push(comando);
        _rehacer.Clear();
    }

    public int Crear(Tarea tarea)
    {
        Ejecutar(new ComandoCrear(_repo, _bus, tarea));
        return tarea.Id!.Value;
    }

    public void Iniciar(int id) => Ejecutar(new ComandoAvanzar(_repo, _bus, id, "iniciar"));

    public void Completar(int id) => Ejecutar(new ComandoAvanzar(_repo, _bus, id, "completar"));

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

    public bool Deshacer()
    {
        if (_deshacer.Count == 0) return false;
        var comando = _deshacer.Pop();
        comando.Deshacer();
        _rehacer.Push(comando);
        return true;
    }

    public bool Rehacer()
    {
        if (_rehacer.Count == 0) return false;
        var comando = _rehacer.Pop();
        comando.Ejecutar();
        _deshacer.Push(comando);
        return true;
    }
}
