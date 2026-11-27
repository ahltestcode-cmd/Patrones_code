using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class Carpeta : IEnumerable<string>
{
    private readonly string _nombre;
    private readonly List<Carpeta> _hijos;

    public Carpeta(string nombre, params Carpeta[] hijos)
    {
        _nombre = nombre;
        _hijos = hijos.ToList();
    }

    public IEnumerator<string> GetEnumerator()
    {
        yield return _nombre;
        foreach (var hijo in _hijos)
            foreach (var nombre in hijo)
                yield return nombre;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

class Program
{
    static void Main()
    {
        var arbol = new Carpeta("raiz", new Carpeta("a", new Carpeta("a1")), new Carpeta("b"));
        Console.WriteLine(string.Join(", ", arbol)); // raiz, a, a1, b
    }
}
