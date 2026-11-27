namespace Notificaciones.Tests;

public class CanalesTests
{
    private static Mensaje Ejemplo() =>
        new MensajeBuilder().ConAsunto("Hola").ConCuerpo("Cuerpo")
            .ConCorreo("ana@example.com").ConTelefono("600123456").Construir();

    [Fact]
    public void CorreoUsaElRemitenteDeLaConfiguracion()
    {
        var config = Configuracion.Instancia;
        var original = config.Remitente;
        config.Remitente = "ventas@tienda.example";
        string texto;
        try
        {
            texto = new CreadorCorreo(new FormatoPlano()).Enviar(Ejemplo());
        }
        finally
        {
            config.Remitente = original;
        }
        Assert.Equal("De ventas@tienda.example a ana@example.com: [NORMAL] Hola: Cuerpo", texto);
    }

    [Fact]
    public void SmsRecortaElCuerpo()
    {
        var m = new MensajeBuilder().ConCuerpo(new string('x', 50)).ConTelefono("600").Construir();
        Assert.Equal("SMS a 600: " + new string('x', 40), new CreadorSms().Enviar(m));
    }

    [Fact]
    public void CorreoSinDireccionFalla()
    {
        var m = new MensajeBuilder().ConCuerpo("hola").ConTelefono("600").Construir();
        Assert.Throws<ArgumentException>(() => new CreadorCorreo(new FormatoPlano()).Enviar(m));
    }

    [Fact]
    public void CadaCreadorFabricaSuCanal()
    {
        Assert.IsType<CanalCorreo>(new CreadorCorreo(new FormatoPlano()).CrearCanal());
        Assert.IsType<CanalSms>(new CreadorSms().CrearCanal());
    }
}
