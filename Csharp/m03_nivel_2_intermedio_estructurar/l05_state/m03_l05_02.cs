using System;

interface IEstado
{
    void Play(Reproductor r);
    void Pausa(Reproductor r);
    void Parar(Reproductor r);
}

class Parado : IEstado
{
    public void Play(Reproductor r)
    {
        Console.WriteLine("Empieza la música");
        r.CambiarEstado(new Reproduciendo());
    }
    public void Pausa(Reproductor r) => Console.WriteLine("Nada que pausar");
    public void Parar(Reproductor r) => Console.WriteLine("Ya está parado");
}

class Reproduciendo : IEstado
{
    public void Play(Reproductor r) => Console.WriteLine("Ya está sonando");
    public void Pausa(Reproductor r)
    {
        Console.WriteLine("En pausa");
        r.CambiarEstado(new EnPausa());
    }
    public void Parar(Reproductor r)
    {
        Console.WriteLine("Parado");
        r.CambiarEstado(new Parado());
    }
}

class EnPausa : IEstado
{
    public void Play(Reproductor r)
    {
        Console.WriteLine("Se reanuda");
        r.CambiarEstado(new Reproduciendo());
    }
    public void Pausa(Reproductor r) => Console.WriteLine("Ya está en pausa");
    public void Parar(Reproductor r)
    {
        Console.WriteLine("Parado");
        r.CambiarEstado(new Parado());
    }
}

class Reproductor
{
    public IEstado Estado { get; private set; } = new Parado();

    public void CambiarEstado(IEstado estado) => Estado = estado;

    public void Play() => Estado.Play(this);
    public void Pausa() => Estado.Pausa(this);
    public void Parar() => Estado.Parar(this);
}

class Programa
{
    static void Main()
    {
        var r = new Reproductor();
        r.Play();    // Empieza la música
        r.Pausa();   // En pausa
        r.Pausa();   // Ya está en pausa
        r.Play();    // Se reanuda
        r.Parar();   // Parado
    }
}
