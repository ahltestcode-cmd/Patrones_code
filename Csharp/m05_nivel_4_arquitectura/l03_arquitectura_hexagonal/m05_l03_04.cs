using System;
using System.Collections.Generic;

public class NotificadorEspia : INotificador
{
    public List<string> Mensajes { get; } = new();

    public void Avisar(string mensaje) => Mensajes.Add(mensaje);
}

public static class Pruebas
{
    public static void ProbarServicio()
    {
        var espia = new NotificadorEspia();
        var servicio = new ServicioRegistro(new RepositorioMemoria(), espia);

        servicio.Ejecutar("luis@correo.com", "Luis");
        if (espia.Mensajes.Count != 1 || espia.Mensajes[0] != "Bienvenido, Luis")
            throw new Exception("Aviso incorrecto");

        try
        {
            servicio.Ejecutar("luis@correo.com", "Luis");
            throw new Exception("Debía fallar");
        }
        catch (InvalidOperationException) { }

        if (espia.Mensajes.Count != 1)
            throw new Exception("No debía avisar por el duplicado");
        Console.WriteLine("Pruebas OK"); // Salida: Pruebas OK
    }
}
