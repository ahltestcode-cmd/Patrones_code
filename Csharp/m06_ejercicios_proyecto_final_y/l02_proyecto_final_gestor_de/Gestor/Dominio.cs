namespace Gestor;

public interface IComponente
{
    string Titulo { get; }
    int Pendientes();
    IEnumerable<Tarea> Recorrer();
}

public abstract class Estado
{
    public static readonly Estado Pendiente = new EstadoPendiente();
    public static readonly Estado EnCurso = new EstadoEnCurso();
    public static readonly Estado Hecha = new EstadoHecha();

    public abstract string Nombre { get; }

    public virtual void Iniciar(Tarea tarea) =>
        throw new InvalidOperationException($"No se puede iniciar una tarea {Nombre}");

    public virtual void Completar(Tarea tarea) =>
        throw new InvalidOperationException($"No se puede completar una tarea {Nombre}");

    public static Estado Desde(string nombre) => nombre switch
    {
        "pendiente" => Pendiente,
        "en curso" => EnCurso,
        "hecha" => Hecha,
        _ => throw new ArgumentException($"Estado desconocido: {nombre}")
    };
}

sealed class EstadoPendiente : Estado
{
    public override string Nombre => "pendiente";
    public override void Iniciar(Tarea tarea) => tarea.EstadoActual = EnCurso;
}

sealed class EstadoEnCurso : Estado
{
    public override string Nombre => "en curso";
    public override void Completar(Tarea tarea) => tarea.EstadoActual = Hecha;
}

sealed class EstadoHecha : Estado
{
    public override string Nombre => "hecha";
}

public class Tarea : IComponente
{
    public int? Id { get; set; }
    public string Titulo { get; set; }
    public int Prioridad { get; }
    public List<string> Etiquetas { get; }
    public Estado EstadoActual { get; set; } = Estado.Pendiente;

    public Tarea(string titulo, int prioridad = 3, IEnumerable<string>? etiquetas = null)
    {
        Titulo = titulo;
        Prioridad = prioridad;
        Etiquetas = new List<string>(etiquetas ?? new List<string>());
    }

    public void Iniciar() => EstadoActual.Iniciar(this);

    public void Completar() => EstadoActual.Completar(this);

    public int Pendientes() => EstadoActual == Estado.Hecha ? 0 : 1;

    public IEnumerable<Tarea> Recorrer()
    {
        yield return this;
    }

    public Tarea Clonar() => new(Titulo, Prioridad, Etiquetas) { Id = Id, EstadoActual = EstadoActual };
}

public class TareaBuilder
{
    private string _titulo = "";
    private int _prioridad = 3;
    private readonly List<string> _etiquetas = new();

    public TareaBuilder ConTitulo(string titulo)
    {
        _titulo = titulo;
        return this;
    }

    public TareaBuilder ConPrioridad(int prioridad)
    {
        _prioridad = prioridad;
        return this;
    }

    public TareaBuilder ConEtiqueta(string etiqueta)
    {
        _etiquetas.Add(etiqueta);
        return this;
    }

    public Tarea Construir()
    {
        if (string.IsNullOrWhiteSpace(_titulo))
            throw new ArgumentException("La tarea necesita título");
        if (_prioridad < 1 || _prioridad > 5)
            throw new ArgumentException("La prioridad va de 1 a 5");
        return new Tarea(_titulo, _prioridad, _etiquetas);
    }
}
