namespace Notificaciones;

public sealed class Configuracion
{
    private static readonly Lazy<Configuracion> _instancia = new(() => new Configuracion());

    private Configuracion() { }

    public static Configuracion Instancia => _instancia.Value;

    public string Remitente { get; set; } = "avisos@tienda.example";
}
