using System;
using System.Collections.Generic;

public class Enemigo
{
    public string Nombre;
    public List<string> Objetos = new List<string>();

    public Enemigo Clonar()
    {
        var copia = (Enemigo)MemberwiseClone();       // copia los campos simples
        copia.Objetos = new List<string>(Objetos);    // lista nueva: copia profunda
        return copia;
    }
}

public class Programa
{
    public static void Main()
    {
        var baseE = new Enemigo { Nombre = "Orco" };
        baseE.Objetos.Add("espada");

        var clon = baseE.Clonar();
        clon.Objetos.Add("escudo");

        Console.WriteLine(string.Join(", ", baseE.Objetos)); // espada
        Console.WriteLine(string.Join(", ", clon.Objetos));  // espada, escudo
        Console.WriteLine(ReferenceEquals(baseE.Objetos, clon.Objetos)); // False
    }
}
