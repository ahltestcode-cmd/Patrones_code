using System;
using System.Collections.Generic;
using System.Linq;

interface IComponente
{
    string Nombre { get; }
    int Tamano();
    void Mostrar(int nivel = 0);
}

class Archivo : IComponente
{
    private readonly int _tamano;
    public string Nombre { get; }
    public Archivo(string nombre, int tamano) { Nombre = nombre; _tamano = tamano; }

    public int Tamano() => _tamano;
    public void Mostrar(int nivel = 0) =>
        Console.WriteLine(new string(' ', nivel * 2) + $"{Nombre} ({_tamano})");
}

class Carpeta : IComponente
{
    private readonly List<IComponente> _hijos = new List<IComponente>();
    public string Nombre { get; }
    public Carpeta(string nombre) { Nombre = nombre; }

    public Carpeta Agregar(IComponente hijo) { _hijos.Add(hijo); return this; }
    public void Quitar(IComponente hijo) => _hijos.Remove(hijo);

    public int Tamano() => _hijos.Sum(h => h.Tamano());

    public void Mostrar(int nivel = 0)
    {
        Console.WriteLine(new string(' ', nivel * 2) + $"{Nombre}/ ({Tamano()})");
        foreach (var h in _hijos) h.Mostrar(nivel + 1);
    }
}

class Program
{
    static void Main()
    {
        var raiz = new Carpeta("raiz");
        var fotos = new Carpeta("fotos");
        fotos.Agregar(new Archivo("playa.jpg", 300)).Agregar(new Archivo("monte.jpg", 200));
        raiz.Agregar(new Archivo("notas.txt", 5)).Agregar(fotos);

        raiz.Mostrar();
        // raiz/ (505)
        //   notas.txt (5)
        //   fotos/ (500)
        //     playa.jpg (300)
        //     monte.jpg (200)
        Console.WriteLine(raiz.Tamano());  // 505
        Console.WriteLine(fotos.Tamano()); // 500
    }
}
