using System;
using System.Collections;
using System.Collections.Generic;

class Playlist : IEnumerable<string>
{
    private readonly List<string> _canciones = new List<string>();

    public void Agregar(string titulo) => _canciones.Add(titulo);

    public IEnumerator<string> GetEnumerator()
    {
        foreach (var t in _canciones) yield return t;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<string> Inverso()
    {
        for (int i = _canciones.Count - 1; i >= 0; i--)
            yield return _canciones[i];
    }
}

class Program
{
    static void Main()
    {
        var lista = new Playlist();
        lista.Agregar("Alba");
        lista.Agregar("Marea");
        lista.Agregar("Faro");

        Console.WriteLine(string.Join(", ", lista));           // Alba, Marea, Faro
        Console.WriteLine(string.Join(", ", lista.Inverso())); // Faro, Marea, Alba
    }
}
