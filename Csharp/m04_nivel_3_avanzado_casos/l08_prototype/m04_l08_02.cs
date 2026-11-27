using System;
using System.Collections.Generic;

public class Enemigo
{
    public string Nombre;
    public List<string> Objetos = new List<string>();

    public Enemigo SuperficialClon()
    {
        return (Enemigo)MemberwiseClone(); // copia superficial
    }
}

public class Programa
{
    public static void Main()
    {
        var baseE = new Enemigo { Nombre = "Orco" };
        baseE.Objetos.Add("espada");

        var clon = baseE.SuperficialClon();
        clon.Objetos.Add("escudo");

        Console.WriteLine(string.Join(", ", baseE.Objetos)); // espada, escudo
        Console.WriteLine(ReferenceEquals(baseE.Objetos, clon.Objetos)); // True
    }
}
