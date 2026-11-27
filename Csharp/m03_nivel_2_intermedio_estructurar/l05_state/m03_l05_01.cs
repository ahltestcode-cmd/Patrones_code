using System;

class Reproductor
{
    private string estado = "parado";

    public void Play()
    {
        if (estado == "parado")
        {
            estado = "reproduciendo";
            Console.WriteLine("Empieza la música");
        }
        else if (estado == "pausa")
        {
            estado = "reproduciendo";
            Console.WriteLine("Se reanuda");
        }
        else
        {
            Console.WriteLine("Ya está sonando");
        }
    }

    public void Pausa()
    {
        if (estado == "reproduciendo")
        {
            estado = "pausa";
            Console.WriteLine("En pausa");
        }
        else
        {
            Console.WriteLine("Nada que pausar");
        }
    }
}

class Programa
{
    static void Main()
    {
        var r = new Reproductor();
        r.Play();   // Empieza la música
        r.Pausa();  // En pausa
        r.Play();   // Se reanuda
    }
}
