using System;

interface ITarifa { double Aplicar(double precio); }

class Normal : ITarifa
{
    public double Aplicar(double precio) => precio;
}

class Vip : ITarifa
{
    public double Aplicar(double precio) => precio * 0.9;
}

class Program
{
    static double Cobrar(ITarifa t, double precio) => t.Aplicar(precio); // no cambia
    static void Main() => Console.WriteLine(Cobrar(new Vip(), 100)); // 90
}
