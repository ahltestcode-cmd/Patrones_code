namespace Notificaciones.Tests;

public class ConfiguracionTests
{
    [Fact]
    public void SiempreLaMismaInstancia()
    {
        Assert.Same(Configuracion.Instancia, Configuracion.Instancia);
    }

    [Fact]
    public void UnCambioSeVeDesdeOtroAcceso()
    {
        var config = Configuracion.Instancia;
        var original = config.Remitente;
        config.Remitente = "otro@tienda.example";
        try
        {
            Assert.Equal("otro@tienda.example", Configuracion.Instancia.Remitente);
        }
        finally
        {
            config.Remitente = original;
        }
    }
}
