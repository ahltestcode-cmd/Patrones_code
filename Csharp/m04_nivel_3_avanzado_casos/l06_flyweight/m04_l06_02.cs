using System;
using System.Collections.Generic;

class TipoArbol
{
    private readonly string _nombre;   // intrínseco: inmutable
    private readonly string _textura;

    public TipoArbol(string nombre, string textura)
    {
        _nombre = nombre;
        _textura = textura;
    }

    public string Dibujar(int x, int y) => $"{_nombre} en ({x}, {y})";
}

class FabricaTipos
{
    private readonly Dictionary<string, TipoArbol> _tipos = new();

    public TipoArbol Obtener(string nombre, string textura)
    {
        if (!_tipos.ContainsKey(nombre))
            _tipos[nombre] = new TipoArbol(nombre, textura);
        return _tipos[nombre];
    }

    public int Total => _tipos.Count;
}

class Arbol
{
    private readonly int _x, _y;
    private readonly TipoArbol _tipo;  // referencia compartida

    public Arbol(int x, int y, TipoArbol tipo)
    {
        _x = x; _y = y; _tipo = tipo;
    }

    public TipoArbol Tipo => _tipo;
    public string Dibujar() => _tipo.Dibujar(_x, _y);
}

class Programa
{
    static void Main()
    {
        var fabrica = new FabricaTipos();
        var arboles = new List<Arbol>
        {
            new Arbol(1, 2, fabrica.Obtener("pino", new string('p', 5000))),
            new Arbol(5, 7, fabrica.Obtener("pino", new string('p', 5000))),
            new Arbol(9, 3, fabrica.Obtener("roble", new string('r', 5000))),
        };
        Console.WriteLine(arboles[0].Dibujar());  // pino en (1, 2)
        Console.WriteLine(ReferenceEquals(arboles[0].Tipo, arboles[1].Tipo)); // True
        Console.WriteLine(fabrica.Total);         // 2
    }
}
