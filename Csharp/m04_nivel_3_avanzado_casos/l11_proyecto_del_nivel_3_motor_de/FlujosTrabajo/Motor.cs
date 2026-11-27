namespace FlujosTrabajo;

public interface IMemento
{
}

public class Motor
{
    private sealed class Foto : IMemento
    {
        public int Indice { get; }
        public string[] Registro { get; }
        public string Estado { get; }

        public Foto(int indice, string[] registro, string estado)
        {
            Indice = indice;
            Registro = registro;
            Estado = estado;
        }
    }

    private readonly List<Paso> _pasos;
    private readonly Regla _regla;
    private int _indice;
    private List<string> _registro = new();

    public Solicitud? Solicitud { get; private set; }
    public IReadOnlyList<string> Registro => _registro.ToList();

    public Motor(Flujo flujo, Regla regla)
    {
        _pasos = flujo.ToList();
        _regla = regla;
    }

    public void Iniciar(Solicitud solicitud)
    {
        Solicitud = solicitud;
        _indice = 0;
        _registro = new List<string>();
        var error = _regla.Validar(solicitud);
        if (error != null)
        {
            solicitud.Estado = "rechazada";
            solicitud.Motivo = error;
        }
        else
        {
            solicitud.Estado = _pasos.Count == 0 ? "completada" : "en_curso";
        }
    }

    public void Avanzar()
    {
        if (Solicitud == null || Solicitud.Estado != "en_curso")
        {
            throw new InvalidOperationException("El flujo no está en curso");
        }
        _registro.Add(_pasos[_indice].Aceptar(new VisitanteDescripcion()));
        _indice++;
        if (_indice == _pasos.Count)
        {
            Solicitud.Estado = "completada";
        }
    }

    public IMemento CrearMemento() => new Foto(_indice, _registro.ToArray(), Solicitud!.Estado);

    public void Restaurar(IMemento memento)
    {
        var foto = (Foto)memento;
        _indice = foto.Indice;
        _registro = foto.Registro.ToList();
        Solicitud!.Estado = foto.Estado;
    }
}

public class Historial
{
    private readonly Motor _motor;
    private readonly Stack<IMemento> _pila = new();

    public Historial(Motor motor)
    {
        _motor = motor;
    }

    public void Avanzar()
    {
        var foto = _motor.CrearMemento();
        _motor.Avanzar();
        _pila.Push(foto);
    }

    public bool Deshacer()
    {
        if (_pila.Count == 0)
        {
            return false;
        }
        _motor.Restaurar(_pila.Pop());
        return true;
    }
}
