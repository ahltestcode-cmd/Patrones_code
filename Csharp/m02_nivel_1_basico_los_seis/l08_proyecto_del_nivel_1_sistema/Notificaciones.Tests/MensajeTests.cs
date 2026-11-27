namespace Notificaciones.Tests;

public class MensajeTests
{
    private static MensajeBuilder Base() =>
        new MensajeBuilder().ConAsunto("Hola").ConCuerpo("Cuerpo");

    [Fact]
    public void ConstruyeMensajeValido()
    {
        var m = Base().ConCorreo("ana@example.com").ConPrioridad("alta").Construir();
        Assert.Equal("ana@example.com", m.Correo);
        Assert.Equal("alta", m.Prioridad);
        Assert.Null(m.Telefono);
    }

    [Fact]
    public void PrioridadPorDefectoEsNormal()
    {
        Assert.Equal("normal", Base().ConCorreo("a@b.c").Construir().Prioridad);
    }

    [Fact]
    public void SinDestinoFalla()
    {
        Assert.Throws<ArgumentException>(() => Base().Construir());
    }

    [Fact]
    public void SinCuerpoFalla()
    {
        Assert.Throws<ArgumentException>(() => new MensajeBuilder().ConCorreo("a@b.c").Construir());
    }

    [Fact]
    public void PrioridadInvalidaFalla()
    {
        Assert.Throws<ArgumentException>(() => Base().ConCorreo("a@b.c").ConPrioridad("urgente").Construir());
    }
}
