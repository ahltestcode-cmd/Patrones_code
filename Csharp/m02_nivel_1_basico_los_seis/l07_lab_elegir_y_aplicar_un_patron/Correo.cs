namespace Lab;

public class Correo
{
    public IReadOnlyList<string> Destinatarios { get; }
    public string Asunto { get; }
    public string Cuerpo { get; }
    public IReadOnlyList<string> Adjuntos { get; }
    public bool Urgente { get; }

    public Correo(IEnumerable<string> destinatarios, string asunto, string cuerpo,
                  IEnumerable<string> adjuntos, bool urgente)
    {
        Destinatarios = destinatarios.ToList();
        Asunto = asunto;
        Cuerpo = cuerpo;
        Adjuntos = adjuntos.ToList();
        Urgente = urgente;
    }
}

public class CorreoBuilder
{
    private readonly List<string> _destinatarios = new();
    private readonly List<string> _adjuntos = new();
    private string _asunto = "";
    private string _cuerpo = "";
    private bool _urgente;

    public CorreoBuilder Para(string destinatario) { _destinatarios.Add(destinatario); return this; }
    public CorreoBuilder ConAsunto(string asunto) { _asunto = asunto; return this; }
    public CorreoBuilder ConCuerpo(string cuerpo) { _cuerpo = cuerpo; return this; }
    public CorreoBuilder Adjuntar(string archivo) { _adjuntos.Add(archivo); return this; }
    public CorreoBuilder MarcarUrgente() { _urgente = true; return this; }

    public Correo Construir()
    {
        if (_destinatarios.Count == 0)
            throw new InvalidOperationException("Falta al menos un destinatario");
        if (string.IsNullOrEmpty(_asunto))
            throw new InvalidOperationException("Falta el asunto");
        return new Correo(_destinatarios, _asunto, _cuerpo, _adjuntos, _urgente);
    }
}
