using System;
using System.Collections.Generic;

interface IPrecios
{
    double Precio(string producto);
}

class ServicioPrecios : IPrecios
{
    public int Llamadas { get; private set; }

    public double Precio(string producto)
    {
        Llamadas++;
        var datos = new Dictionary<string, double> { ["pan"] = 1.2, ["leche"] = 0.9 };
        return datos[producto];
    }
}

class ProxyCachePrecios : IPrecios
{
    private readonly IPrecios _real;
    private readonly Dictionary<string, double> _cache = new();

    public ProxyCachePrecios(IPrecios real) { _real = real; }

    public double Precio(string producto)
    {
        if (!_cache.TryGetValue(producto, out var valor))
        {
            valor = _real.Precio(producto);
            _cache[producto] = valor;
        }
        return valor;
    }
}

class Program
{
    static void Main()
    {
        var real = new ServicioPrecios();
        IPrecios proxy = new ProxyCachePrecios(real);
        Console.WriteLine(proxy.Precio("pan"));    // 1,2 (según cultura; puede salir 1.2)
        Console.WriteLine(proxy.Precio("pan"));    // desde la caché
        Console.WriteLine(proxy.Precio("leche"));  // 0,9
        Console.WriteLine(real.Llamadas);          // 2
    }
}
