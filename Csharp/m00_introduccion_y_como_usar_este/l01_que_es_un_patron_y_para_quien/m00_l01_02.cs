using System;

interface IDescuento
{
    double Aplicar(double precio);
}

class SinDescuento : IDescuento
{
    public double Aplicar(double precio) => precio;
}

class DescuentoVip : IDescuento
{
    public double Aplicar(double precio) => precio * 0.90;
}

class DescuentoEmpleado : IDescuento
{
    public double Aplicar(double precio) => precio * 0.70;
}

class Programa
{
    static double PrecioFinal(double precio, IDescuento descuento)
        => descuento.Aplicar(precio);

    static void Main()
    {
        Console.WriteLine(PrecioFinal(100, new DescuentoVip()));      // 90
        Console.WriteLine(PrecioFinal(100, new DescuentoEmpleado())); // 70
    }
}
