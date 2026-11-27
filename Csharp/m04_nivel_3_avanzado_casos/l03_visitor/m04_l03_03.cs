using System;
using System.Collections.Generic;
using System.Linq;

public class TamanoVisitante : IVisitante
{
    public int VisitarArchivo(Archivo archivo) => archivo.Tamano;

    public int VisitarCarpeta(Carpeta carpeta) =>
        carpeta.Hijos.Sum(h => h.Aceptar(this));
}

public class ListadoVisitante : IVisitante
{
    public List<string> Lineas { get; } = new List<string>();
    private int _nivel = 0;

    public int VisitarArchivo(Archivo archivo)
    {
        Lineas.Add(new string(' ', 2 * _nivel) + archivo.Nombre);
        return 0;
    }

    public int VisitarCarpeta(Carpeta carpeta)
    {
        Lineas.Add(new string(' ', 2 * _nivel) + carpeta.Nombre + "/");
        _nivel++;
        foreach (var hijo in carpeta.Hijos)
        {
            hijo.Aceptar(this);
        }
        _nivel--;
        return 0;
    }
}

public static class Programa
{
    public static void Main()
    {
        var raiz = new Carpeta("raiz", new IElemento[]
        {
            new Archivo("a.txt", 10),
            new Carpeta("docs", new IElemento[]
            {
                new Archivo("b.md", 5),
                new Archivo("c.md", 7)
            })
        });
        Console.WriteLine(raiz.Aceptar(new TamanoVisitante())); // 22
        var listado = new ListadoVisitante();
        raiz.Aceptar(listado);
        Console.WriteLine(string.Join("\n", listado.Lineas));
        // raiz/
        //   a.txt
        //   docs/
        //     b.md
        //     c.md
    }
}
