using System;
using System.Collections.Generic;

class Falso : IPrecios
{
    public List<string> Llamadas = new();
    public double Precio(string producto)
    {
        Llamadas.Add(producto);
        return 1.0;
    }
}

class Program
{
    static void Main()
    {
        // Reutiliza IPrecios y ProxyCachePrecios de la sección anterior
        var falso = new Falso();
        var proxy = new ProxyCachePrecios(falso);
        proxy.Precio("x");
        proxy.Precio("x");
        proxy.Precio("y");
        Console.WriteLine(string.Join(",", falso.Llamadas)); // x,y
    }
}
