using System;

IFigura[] figuras = { new Cuadrado(2), new Circulo(1) };
foreach (var f in figuras)
    Console.WriteLine($"{f.Area():F2}");  // 4,00 y 3,14 (la coma depende de tu configuración regional)

interface IFigura
{
    double Area();
}

class Cuadrado : IFigura
{
    private readonly double _lado;
    public Cuadrado(double lado) { _lado = lado; }
    public double Area() => _lado * _lado;
}

class Circulo : IFigura
{
    private readonly double _radio;
    public Circulo(double radio) { _radio = radio; }
    public double Area() => Math.PI * _radio * _radio;
}
