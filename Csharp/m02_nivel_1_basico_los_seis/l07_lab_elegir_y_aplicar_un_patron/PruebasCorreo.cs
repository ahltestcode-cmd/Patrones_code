namespace Lab;

public static class PruebasCorreo
{
    public static void Ejecutar()
    {
        var correo = new CorreoBuilder()
            .Para("ana@ejemplo.com")
            .Para("luis@ejemplo.com")
            .ConAsunto("Reunión")
            .ConCuerpo("A las 10")
            .Adjuntar("agenda.pdf")
            .MarcarUrgente()
            .Construir();
        Comprobar.Igual(2, correo.Destinatarios.Count, "destinatarios");
        Comprobar.Igual("Reunión", correo.Asunto, "asunto");
        Comprobar.Igual("agenda.pdf", correo.Adjuntos[0], "adjunto");
        Comprobar.Cierto(correo.Urgente, "urgente");

        Comprobar.Lanza<InvalidOperationException>(
            () => new CorreoBuilder().ConAsunto("Hola").Construir(), "sin destinatario");
        Comprobar.Lanza<InvalidOperationException>(
            () => new CorreoBuilder().Para("ana@ejemplo.com").Construir(), "sin asunto");

        var builder = new CorreoBuilder().Para("ana@ejemplo.com").ConAsunto("Hola");
        var primero = builder.Construir();
        builder.Adjuntar("extra.pdf");
        Comprobar.Igual(0, primero.Adjuntos.Count, "no comparte estado");

        Console.WriteLine("OK correo");
    }
}
