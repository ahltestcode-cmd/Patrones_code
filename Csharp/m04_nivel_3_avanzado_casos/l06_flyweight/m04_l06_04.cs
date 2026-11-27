using System;
using System.Collections.Generic;
using System.Diagnostics;

class TipoArbol
{
    public string Nombre;
    public TipoArbol(string nombre) { Nombre = nombre; }
}

class FabricaTipos
{
    private readonly Dictionary<string, TipoArbol> _tipos = new();

    public TipoArbol Obtener(string nombre)
    {
        if (!_tipos.ContainsKey(nombre))
            _tipos[nombre] = new TipoArbol(nombre);
        return _tipos[nombre];
    }

    public int Total => _tipos.Count;
}

class Programa
{
    static void Main()
    {
        var fabrica = new FabricaTipos();
        for (int i = 0; i < 1000; i++) fabrica.Obtener("pino");
        if (!ReferenceEquals(fabrica.Obtener("pino"), fabrica.Obtener("pino")))
            throw new Exception("No es el mismo objeto");
        if (fabrica.Total != 1)
            throw new Exception("Se crearon más tipos de los esperados");
        Console.WriteLine("Pruebas correctas"); // Pruebas correctas
    }
}
