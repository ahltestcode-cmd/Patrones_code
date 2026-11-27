using System;
using System.Collections.Generic;
using System.Linq;

interface IFigura { double Area(); }

class Cuadrado : IFigura
{
    private readonly double _lado;
    public Cuadrado(double lado) { _lado = lado; }
    public double Area() => _lado * _lado;
}

class Programa
{
    static void Main()
    {
        var figuras = new List<IFigura> { new Cuadrado(2), new Cuadrado(3) };
        Console.WriteLine(string.Join(", ", figuras.Select(f => f.Area()))); // 4, 9
    }
}
