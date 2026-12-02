using System;

public interface IDescuento
{
    double Aplicar(double total);
}

public class SinDescuento : IDescuento
{
    public double Aplicar(double total) => total;
}

public class Vip : IDescuento
{
    public double Aplicar(double total) => total * 0.8;
}

public class Pedido
{
    private readonly double _total;
    private readonly IDescuento _descuento;

    public Pedido(double total, IDescuento descuento)
    {
        _total = total;
        _descuento = descuento;
    }

    public double APagar() => _descuento.Aplicar(_total);
}

public class Programa
{
    public static void Main()
    {
        Console.WriteLine(new Pedido(100, new SinDescuento()).APagar()); // 100
        Console.WriteLine(new Pedido(100, new Vip()).APagar());          // 80
    }
}
