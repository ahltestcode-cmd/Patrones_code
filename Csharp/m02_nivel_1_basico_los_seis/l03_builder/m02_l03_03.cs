using System;
using System.Collections.Generic;

public class Pizza
{
    public string Masa { get; }
    public List<string> Ingredientes { get; }
    public Pizza(string masa, List<string> ingredientes)
    {
        Masa = masa; Ingredientes = ingredientes;
    }
}

public class PizzaBuilder
{
    private string _masa = "clasica";
    private readonly List<string> _ingredientes = new List<string>();

    public PizzaBuilder ConMasa(string masa) { _masa = masa; return this; }
    public PizzaBuilder AgregarIngrediente(string i) { _ingredientes.Add(i); return this; }

    public Pizza Build()
    {
        if (_ingredientes.Count == 0)
            throw new InvalidOperationException("La pizza necesita al menos un ingrediente");
        if (_ingredientes.Count > 5)
            throw new InvalidOperationException("Maximo 5 ingredientes");
        return new Pizza(_masa, new List<string>(_ingredientes));
    }
}

public static class Programa
{
    public static void Main()
    {
        try { new PizzaBuilder().ConMasa("fina").Build(); }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e.Message); // La pizza necesita al menos un ingrediente
        }

        Pizza ok = new PizzaBuilder().AgregarIngrediente("queso").Build();
        Console.WriteLine(ok.Ingredientes[0]); // queso
    }
}
