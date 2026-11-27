namespace Notificaciones;

public record Mensaje(string Asunto, string Cuerpo, string? Correo, string? Telefono, string Prioridad);

public class MensajeBuilder
{
    private static readonly string[] Prioridades = { "baja", "normal", "alta" };

    private string _asunto = "";
    private string _cuerpo = "";
    private string? _correo;
    private string? _telefono;
    private string _prioridad = "normal";

    public MensajeBuilder ConAsunto(string asunto) { _asunto = asunto; return this; }
    public MensajeBuilder ConCuerpo(string cuerpo) { _cuerpo = cuerpo; return this; }
    public MensajeBuilder ConCorreo(string correo) { _correo = correo; return this; }
    public MensajeBuilder ConTelefono(string telefono) { _telefono = telefono; return this; }
    public MensajeBuilder ConPrioridad(string prioridad) { _prioridad = prioridad; return this; }

    public Mensaje Construir()
    {
        if (string.IsNullOrEmpty(_correo) && string.IsNullOrEmpty(_telefono))
            throw new ArgumentException("Hace falta correo o teléfono");
        if (string.IsNullOrEmpty(_cuerpo))
            throw new ArgumentException("El cuerpo es obligatorio");
        if (!Prioridades.Contains(_prioridad))
            throw new ArgumentException($"Prioridad no válida: {_prioridad}");
        return new Mensaje(_asunto, _cuerpo, _correo, _telefono, _prioridad);
    }
}
