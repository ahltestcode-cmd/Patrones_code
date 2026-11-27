using System;
using System.Collections;
using System.Collections.Generic;

class Playlist : IEnumerable<string>
{
    private readonly List<string> _canciones = new List<string>();

    public void Agregar(string titulo) => _canciones.Add(titulo);

    public IEnumerator<string> GetEnumerator()
    {
        foreach (var titulo in _canciones)
            yield return titulo;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

class Program
{
    static void Main()
    {
        var lista = new Playlist();
        lista.Agregar("Alba");
        lista.Agregar("Marea");

        foreach (var titulo in lista)
            Console.WriteLine(titulo);
        // Alba
        // Marea
    }
}
