using System;
using System.Collections.Generic;
using System.Linq;

public interface IProyector { void Encender(); }
public interface ISonido { void Encender(); void FijarVolumen(int nivel); }
public interface IReproductor { void Reproducir(string titulo); }

public class ProyectorFalso : IProyector
{
    private readonly List<string> _r;
    public ProyectorFalso(List<string> r) { _r = r; }
    public void Encender() => _r.Add("proyector.encender");
}

public class SonidoFalso : ISonido
{
    private readonly List<string> _r;
    public SonidoFalso(List<string> r) { _r = r; }
    public void Encender() => _r.Add("sonido.encender");
    public void FijarVolumen(int nivel) => _r.Add($"sonido.volumen={nivel}");
}

public class ReproductorFalso : IReproductor
{
    private readonly List<string> _r;
    public ReproductorFalso(List<string> r) { _r = r; }
    public void Reproducir(string titulo) => _r.Add($"reproducir:{titulo}");
}

public class CineEnCasa
{
    private readonly IProyector _proyector;
    private readonly ISonido _sonido;
    private readonly IReproductor _reproductor;

    public CineEnCasa(IProyector proyector, ISonido sonido, IReproductor reproductor)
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
}

public static class Programa
{
    public static void Main()
    {
        var reg = new List<string>();
        var cine = new CineEnCasa(new ProyectorFalso(reg), new SonidoFalso(reg), new ReproductorFalso(reg));
        cine.VerPelicula("Matrix");

        var esperado = new List<string>
        {
            "proyector.encender", "sonido.encender", "sonido.volumen=5", "reproducir:Matrix"
        };
        if (!reg.SequenceEqual(esperado)) throw new Exception("Orden incorrecto");
        Console.WriteLine("OK: la fachada coordina el orden correcto");
        // OK: la fachada coordina el orden correcto
    }
}
