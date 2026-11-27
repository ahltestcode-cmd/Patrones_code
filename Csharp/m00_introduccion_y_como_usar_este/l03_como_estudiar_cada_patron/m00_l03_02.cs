using System;

// La interfaz fija el papel; cada clase lo cumple a su manera.
interface IRegla
{
    double PrecioFinal(double precio);
}

class Normal : IRegla
{
    public double PrecioFinal(double precio) => precio;
}

class Vip : IRegla
{
    public double PrecioFinal(double precio) => precio * 0.9;
}

class Programa
{
    static double Cobrar(double precio, IRegla regla) => regla.PrecioFinal(precio);

    static void Main()
    {
        Console.WriteLine(Cobrar(100, new Vip()));    // 90
        Console.WriteLine(Cobrar(100, new Normal())); // 100
    }
}
