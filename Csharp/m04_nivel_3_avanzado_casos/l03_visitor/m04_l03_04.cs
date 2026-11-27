using System;
using System.Diagnostics;

public static class Pruebas
{
    public static void Main()
    {
        var vacia = new Carpeta("vacia", new IElemento[0]);
        Trace.Assert(vacia.Aceptar(new TamanoVisitante()) == 0);
        var anidada = new Carpeta("a", new IElemento[]
        {
            new Carpeta("b", new IElemento[] { new Archivo("x", 3) }),
            new Archivo("y", 4)
        });
        Trace.Assert(anidada.Aceptar(new TamanoVisitante()) == 7);
        var listado = new ListadoVisitante();
        new Archivo("solo", 1).Aceptar(listado);
        Trace.Assert(listado.Lineas.Count == 1 && listado.Lineas[0] == "solo");
        Console.WriteLine("OK"); // OK
    }
}
