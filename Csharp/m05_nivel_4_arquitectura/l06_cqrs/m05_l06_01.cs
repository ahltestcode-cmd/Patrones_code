using System;
using System.Collections.Generic;
using System.Linq;

class Catalogo
{
    private readonly Dictionary<string, double> _precios = new();

    // Mal: cambia el estado Y devuelve un dato calculado
    public List<KeyValuePair<string, double>> SubirPrecioYListar(string nombre, double nuevo)
    {
        _precios[nombre] = nuevo;
        return _precios.OrderBy(p => p.Key).ToList();
    }
}

class Program
{
    static void Main()
    {
        var c = new Catalogo();
        Console.WriteLine(c.SubirPrecioYListar("lapiz", 2.0).Count); // 1
    }
}
