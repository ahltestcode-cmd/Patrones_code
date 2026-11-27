using System;

public interface IPrototype
{
    IPrototype Clonar();
}

public class Enemigo : IPrototype
{
    public string Nombre { get; set; }
    public int Vida { get; set; }
    public int Ataque { get; set; }

    public Enemigo(string nombre, int vida, int ataque)
    {
        Nombre = nombre;
        Vida = vida;
        Ataque = ataque;
    }

    public IPrototype Clonar()
    {
        return new Enemigo(Nombre, Vida, Ataque);
    }
}

public class Programa
{
    public static void Main()
    {
        var baseE = new Enemigo("Orco", 100, 12);
        var otro = (Enemigo)baseE.Clonar();
        otro.Nombre = "Orco jefe";
        otro.Vida = 300;

        Console.WriteLine($"{baseE.Nombre} {baseE.Vida}"); // Orco 100
        Console.WriteLine($"{otro.Nombre} {otro.Vida}");   // Orco jefe 300
        Console.WriteLine(ReferenceEquals(baseE, otro));   // False
    }
}
