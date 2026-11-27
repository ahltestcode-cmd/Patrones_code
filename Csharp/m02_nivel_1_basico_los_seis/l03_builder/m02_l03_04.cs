using System;
using System.Collections.Generic;

public class PizzaBuilder
{
    private string _masa = "clasica";
    private readonly List<string> _ingredientes = new List<string>();

    public PizzaBuilder ConMasa(string masa) { _masa = masa; return this; }
    public PizzaBuilder AgregarIngrediente(string i) { _ingredientes.Add(i); return this; }
    public (string, List<string>) Build() =>
        (_masa, new List<string>(_ingredientes));
}

public class Director
{
    public (string, List<string>) Margarita(PizzaBuilder b) =>
        b.ConMasa("fina")
         .AgregarIngrediente("tomate")
         .AgregarIngrediente("mozzarella")
         .Build();
}

public static class Programa
{
    public static void Main()
    {
        var (masa, ingredientes) = new Director().Margarita(new PizzaBuilder());
        Console.WriteLine($"{masa}: {string.Join(", ", ingredientes)}");
        // fina: tomate, mozzarella
    }
}
