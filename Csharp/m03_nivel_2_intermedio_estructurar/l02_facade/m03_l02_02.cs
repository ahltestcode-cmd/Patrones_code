using System;

public class Proyector
{
    public void Encender() => Console.WriteLine("Proyector encendido");
    public void Apagar() => Console.WriteLine("Proyector apagado");
}

public class Sonido
{
    public void Encender() => Console.WriteLine("Sonido encendido");
    public void FijarVolumen(int nivel) => Console.WriteLine($"Volumen a {nivel}");
    public void Apagar() => Console.WriteLine("Sonido apagado");
}

public class Reproductor
{
    public void Reproducir(string titulo) => Console.WriteLine($"Reproduciendo {titulo}");
    public void Detener() => Console.WriteLine("Reproductor detenido");
}

public class CineEnCasa // Facade
{
    private readonly Proyector _proyector;
    private readonly Sonido _sonido;
    private readonly Reproductor _reproductor;

    public CineEnCasa(Proyector proyector, Sonido sonido, Reproductor reproductor)
    {
        _proyector = proyector;
        _sonido = sonido;
        _reproductor = reproductor;
    }

    public void VerPelicula(string titulo)
    {
        _proyector.Encender();
        _sonido.Encender();
        _sonido.FijarVolumen(5);
        _reproductor.Reproducir(titulo);
    }

    public void Terminar()
    {
        _reproductor.Detener();
        _sonido.Apagar();
        _proyector.Apagar();
    }
}

public static class Programa
{
    public static void Main()
    {
        var cine = new CineEnCasa(new Proyector(), new Sonido(), new Reproductor());
        cine.VerPelicula("Matrix");
        // Proyector encendido
        // Sonido encendido
        // Volumen a 5
        // Reproduciendo Matrix
        cine.Terminar();
        // Reproductor detenido
        // Sonido apagado
        // Proyector apagado
    }
}
