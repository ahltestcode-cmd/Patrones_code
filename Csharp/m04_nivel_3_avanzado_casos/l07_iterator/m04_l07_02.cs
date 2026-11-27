using System;
using System.Collections.Generic;

interface IIterador
{
    bool HaySiguiente();
    string Siguiente();
}

class IteradorPlaylist : IIterador
{
    private readonly List<string> _canciones;
    private int _posicion = 0;

    public IteradorPlaylist(List<string> canciones) => _canciones = canciones;

    public bool HaySiguiente() => _posicion < _canciones.Count;

    public string Siguiente() => _canciones[_posicion++];
}

class Playlist
{
    private readonly List<string> _canciones = new List<string>();

    public void Agregar(string titulo) => _canciones.Add(titulo);

    public IIterador CrearIterador() => new IteradorPlaylist(new List<string>(_canciones)); // copia
}

class Program
{
    static void Main()
    {
        var lista = new Playlist();
        lista.Agregar("Alba");
        lista.Agregar("Marea");

        IIterador it = lista.CrearIterador();
        while (it.HaySiguiente())
            Console.WriteLine(it.Siguiente());
        // Alba
        // Marea
    }
}
