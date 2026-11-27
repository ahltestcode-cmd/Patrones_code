namespace Notificaciones;

public interface ICanal
{
    string Enviar(Mensaje mensaje);
}

public class CanalCorreo : ICanal
{
    private readonly IFormato _formato;
    private readonly string _remitente;

    public CanalCorreo(IFormato formato, string remitente)
    {
        _formato = formato;
        _remitente = remitente;
    }

    public string Enviar(Mensaje mensaje)
    {
        if (string.IsNullOrEmpty(mensaje.Correo))
            throw new ArgumentException("El mensaje no tiene correo");
        return $"De {_remitente} a {mensaje.Correo}: {_formato.DarFormato(mensaje)}";
    }
}

public class CanalSms : ICanal
{
    public string Enviar(Mensaje mensaje)
    {
        if (string.IsNullOrEmpty(mensaje.Telefono))
            throw new ArgumentException("El mensaje no tiene teléfono");
        var texto = mensaje.Cuerpo.Length > 40 ? mensaje.Cuerpo[..40] : mensaje.Cuerpo;
        return $"SMS a {mensaje.Telefono}: {texto}";
    }
}

public abstract class CreadorCanal
{
    public abstract ICanal CrearCanal();

    public string Enviar(Mensaje mensaje) => CrearCanal().Enviar(mensaje);
}

public class CreadorCorreo : CreadorCanal
{
    private IFormato _formato;

    public CreadorCorreo(IFormato formato) { _formato = formato; }

    public void CambiarFormato(IFormato formato) { _formato = formato; }

    public override ICanal CrearCanal() =>
        new CanalCorreo(_formato, Configuracion.Instancia.Remitente);
}

public class CreadorSms : CreadorCanal
{
    public override ICanal CrearCanal() => new CanalSms();
}
