using System;
using System.Collections.Generic;

class Archivo
{
    public string Nombre;
    public int Tamano;
    public Archivo(string nombre, int tamano) { Nombre = nombre; Tamano = tamano; }
}

class Carpeta
{
    public string Nombre;
    public List<object> Elementos = new List<object>();
    public Carpeta(string nombre) { Nombre = nombre; }
}

class Program
{
    static int TamanoTotal(object elemento)
    {
        if (elemento is Archivo a) return a.Tamano;
        int total = 0;
        foreach (var hijo in ((Carpeta)elemento).Elementos)
            total += TamanoTotal(hijo);
        return total;
    }

    static void Main()
    {
        var carpeta = new Carpeta("docs");
        carpeta.Elementos.Add(new Archivo("a.txt", 10));
        carpeta.Elementos.Add(new Archivo("b.txt", 20));
        Console.WriteLine(TamanoTotal(carpeta)); // 30
    }
}
