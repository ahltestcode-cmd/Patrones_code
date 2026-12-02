namespace FlujosTrabajo;

public class Motor
{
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
}
