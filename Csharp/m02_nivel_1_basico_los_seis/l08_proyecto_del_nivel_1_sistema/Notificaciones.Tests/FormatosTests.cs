namespace Notificaciones.Tests;

public class FormatosTests
{
    private static Mensaje Ejemplo() =>
        new MensajeBuilder().ConAsunto("Pedido").ConCuerpo("Enviado")
            .ConCorreo("a@b.c").ConPrioridad("alta").Construir();

    [Fact]
    public void FormatoPlano_DaElTextoEsperado()
    {
        Assert.Equal("[ALTA] Pedido: Enviado", new FormatoPlano().DarFormato(Ejemplo()));
    }

    [Fact]
    public void FormatoHtml_DaElTextoEsperado()
    {
        Assert.Equal("<h1>Pedido</h1><p>Enviado</p>", new FormatoHtml().DarFormato(Ejemplo()));
    }
}
