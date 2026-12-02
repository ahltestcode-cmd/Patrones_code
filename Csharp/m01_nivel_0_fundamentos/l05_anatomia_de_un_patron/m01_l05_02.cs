using System;

interface IDescuento                  // rol: Strategy
{
    double Aplicar(double importe);
}

class SinDescuento : IDescuento       // rol: ConcreteStrategy
{
    public double Aplicar(double importe) => importe;
}

class DescuentoVip : IDescuento       // rol: ConcreteStrategy
{
    public double Aplicar(double importe) => importe * 0.9;
}

class Contexto                        // rol: Context
{
    private readonly IDescuento _descuento;
    public Contexto(IDescuento descuento) { _descuento = descuento; }
    public double Calcular(double importe) => _descuento.Aplicar(importe);
}

class Programa
{
    static void Main()
    {
        Console.WriteLine(new Contexto(new DescuentoVip()).Calcular(100));  // 90
        Console.WriteLine(new Contexto(new SinDescuento()).Calcular(100));  // 100
    }
}
