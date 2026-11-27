using System;
using System.Collections.Generic;

class EmisorEspia : IEmisor
{
    public List<(string Destino, string Texto)> Enviados { get; } = new();

    public void Enviar(string destino, string texto) =>
        Enviados.Add((destino, texto));
}

class Pruebas
{
    static void Main()
    {
        var espia = new EmisorEspia();
        new ServicioBienvenida(espia).DarBienvenida("luis");

        if (espia.Enviados.Count != 1 ||
            espia.Enviados[0] != ("luis", "Hola, luis"))
            throw new Exception("Fallo en la prueba");

        Console.WriteLine("OK: el servicio envía un mensaje de bienvenida");
        // Salida: OK: el servicio envía un mensaje de bienvenida
    }
}
