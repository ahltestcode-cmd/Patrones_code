using System;
using System.Collections.Generic;

class Playlist
{
    public List<string> Canciones = new List<string>(); // público

    public void Agregar(string titulo) => Canciones.Add(titulo);
}

class Program
{
    static void Main()
    {
        var lista = new Playlist();
        lista.Agregar("Alba");
        lista.Agregar("Marea");

        for (int i = 0; i < lista.Canciones.Count; i++)
            Console.WriteLine(lista.Canciones[i]);
        // Alba
        // Marea
    }
}
