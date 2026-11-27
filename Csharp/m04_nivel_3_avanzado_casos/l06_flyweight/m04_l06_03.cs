using System;
using System.Collections.Generic;

class ArbolPesado
{
    public int X, Y;
    public string Nombre;
    public string Textura;
}

class TipoArbol
{
    public string Nombre;
    public string Textura;
}

class Arbol
{
    public int X, Y;
    public TipoArbol Tipo;
}

class Programa
{
    const int N = 100_000;

    static void Main()
    {
        long antes = GC.GetTotalMemory(true);
        var pesados = new List<ArbolPesado>();
        for (int i = 0; i < N; i++)
            pesados.Add(new ArbolPesado
            {
                X = i, Y = i, Nombre = "pino",
                Textura = new string('p', 5000) // copia nueva cada vez
            });
        long sinPatron = (GC.GetTotalMemory(true) - antes) / 1024;
        GC.KeepAlive(pesados);
        pesados = null;

        antes = GC.GetTotalMemory(true);
        var tipo = new TipoArbol { Nombre = "pino", Textura = new string('p', 5000) };
        var ligeros = new List<Arbol>();
        for (int i = 0; i < N; i++)
            ligeros.Add(new Arbol { X = i, Y = i, Tipo = tipo });
        long conPatron = (GC.GetTotalMemory(true) - antes) / 1024;
        GC.KeepAlive(ligeros);

        Console.WriteLine($"Sin Flyweight: {sinPatron} KB"); // cientos de miles de KB
        Console.WriteLine($"Con Flyweight: {conPatron} KB"); // unos pocos miles de KB
        Console.WriteLine(conPatron < sinPatron);            // True
    }
}
