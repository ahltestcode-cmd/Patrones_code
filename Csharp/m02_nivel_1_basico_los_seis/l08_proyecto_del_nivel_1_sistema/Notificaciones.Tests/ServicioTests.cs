namespace Notificaciones.Tests;

public class ServicioTests
{
    private class Espia : IObservador
    {
        public List<string> Recibidos { get; } = new();
        public void Actualizar(string evento) => Recibidos.Add(evento);
    }

    private static Mensaje Ejemplo() =>
        new MensajeBuilder().ConAsunto("Hola").ConCuerpo("Cuerpo")
            .ConCorreo("ana@example.com").ConTelefono("600123456").Construir();

    [Fact]
    public void LosObservadoresRecibenElResultado()
    {
        var servicio = new ServicioNotificaciones(new CreadorSms());
        var espia = new Espia();
        var contador = new ContadorEnvios();
        servicio.Suscribir(espia);
        servicio.Suscribir(contador);
        var resultado = servicio.Enviar(Ejemplo());
        Assert.Equal(new[] { resultado }, espia.Recibidos);
        Assert.Equal(1, contador.Total);
    }

    [Fact]
    public void TrasCancelarYaNoAvisa()
    {
        var servicio = new ServicioNotificaciones(new CreadorSms());
        var espia = new Espia();
        servicio.Suscribir(espia);
        servicio.Enviar(Ejemplo());
        servicio.Cancelar(espia);
        servicio.Enviar(Ejemplo());
        Assert.Single(espia.Recibidos);
    }

    [Fact]
    public void CambiarElFormatoEnTiempoDeEjecucion()
    {
        var creador = new CreadorCorreo(new FormatoPlano());
        var servicio = new ServicioNotificaciones(creador);
        var plano = servicio.Enviar(Ejemplo());
        creador.CambiarFormato(new FormatoHtml());
        var html = servicio.Enviar(Ejemplo());
        Assert.Contains("[NORMAL]", plano);
        Assert.DoesNotContain("<h1>", plano);
        Assert.Contains("<h1>Hola</h1>", html);
    }

    [Fact]
    public void ElRegistroGuardaUnaLineaPorEnvio()
    {
        var servicio = new ServicioNotificaciones(new CreadorSms());
        var registro = new RegistroAuditoria();
        servicio.Suscribir(registro);
        servicio.Enviar(Ejemplo());
        servicio.Enviar(Ejemplo());
        Assert.Equal(new[] { "SMS a 600123456: Cuerpo", "SMS a 600123456: Cuerpo" }, registro.Lineas);
    }
}
