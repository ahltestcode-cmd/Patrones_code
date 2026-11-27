using System;
using System.Diagnostics;

class Pruebas
{
    static void Main()
    {
        var r = new Reproductor();
        Debug.Assert(r.Estado is Parado);

        r.Play();
        Debug.Assert(r.Estado is Reproduciendo);

        r.Pausa();
        Debug.Assert(r.Estado is EnPausa);

        r.Play();
        Debug.Assert(r.Estado is Reproduciendo);

        r.Parar();
        Debug.Assert(r.Estado is Parado);

        r.Pausa(); // acción inválida: no cambia nada
        Debug.Assert(r.Estado is Parado);
        Console.WriteLine("Todas las pruebas pasan");
    }
}
