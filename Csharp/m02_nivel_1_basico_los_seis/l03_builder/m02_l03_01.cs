using System;
using System.Collections.Generic;

public class Pizza
{
    public string Tamano { get; }
    public string Masa { get; }
    public List<string> Ingredientes { get; }
    public bool ExtraQueso { get; }
    public bool ParaLlevar { get; }

    public Pizza(string tamano, string masa, List<string> ingredientes,
                 bool extraQueso, bool paraLlevar)
    {
        Tamano = tamano; Masa = masa; Ingredientes = ingredientes;
        ExtraQueso = extraQueso; ParaLlevar = paraLlevar;
    }
}

public static class Programa
{
    public static void Main()
    {
        // ¿Qué significan esos true y false al leer la llamada?
        var p = new Pizza("grande", "fina",
            new List<string> { "jamon", "piña" }, true, false);
        Console.WriteLine($"{p.Tamano} {p.ExtraQueso}"); // grande True
    }
}
