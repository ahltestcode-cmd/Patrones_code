using System;

public class Proyector
{
    public void Encender() => Console.WriteLine("Proyector encendido");
}

public class Sonido
{
    public void Encender() => Console.WriteLine("Sonido encendido");
    public void FijarVolumen(int nivel) => Console.WriteLine($"Volumen a {nivel}");
}

public class Reproductor
{
    public void Reproducir(string titulo) => Console.WriteLine($"Reproduciendo {titulo}");
}

public static class Programa
{
    public static void Main()
    {
        // Cliente sin fachada: conoce tres clases y el orden de los pasos
        var proyector = new Proyector();
        var sonido = new Sonido();
        var reproductor = new Reproductor();

        proyector.Encender();         // Proyector encendido
        sonido.Encender();            // Sonido encendido
        sonido.FijarVolumen(5);       // Volumen a 5
        reproductor.Reproducir("Matrix"); // Reproduciendo Matrix
    }
}
