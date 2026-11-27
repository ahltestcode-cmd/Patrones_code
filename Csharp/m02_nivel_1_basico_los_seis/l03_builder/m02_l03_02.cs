using System;
using System.Collections.Generic;

public class Pizza
{
    public string Tamano { get; }
    public string Masa { get; }
    public IReadOnlyList<string> Ingredientes { get; }
    public bool ExtraQueso { get; }
    public bool ParaLlevar { get; }

    public Pizza(string tamano, string masa, List<string> ingredientes,
                 bool extraQueso, bool paraLlevar)
    {
        Tamano = tamano; Masa = masa; Ingredientes = ingredientes;
        ExtraQueso = extraQueso; ParaLlevar = paraLlevar;
    }

    public override string ToString()
    {
        string extras = Ingredientes.Count > 0
            ? string.Join(", ", Ingredientes) : "sin ingredientes";
        return $"Pizza {Tamano} de masa {Masa} con {extras}" +
               $" (queso extra: {ExtraQueso}, llevar: {ParaLlevar})";
    }
}

public class PizzaBuilder
{
    private string _tamano = "mediana";
    private string _masa = "clasica";
    private readonly List<string> _ingredientes = new List<string>();
    private bool _extraQueso;
    private bool _paraLlevar;

    public PizzaBuilder ConTamano(string tamano) { _tamano = tamano; return this; }
    public PizzaBuilder ConMasa(string masa) { _masa = masa; return this; }
    public PizzaBuilder AgregarIngrediente(string i) { _ingredientes.Add(i); return this; }
    public PizzaBuilder ConExtraQueso() { _extraQueso = true; return this; }
    public PizzaBuilder ParaLlevar() { _paraLlevar = true; return this; }

    public Pizza Build() =>
        new Pizza(_tamano, _masa, new List<string>(_ingredientes),
                  _extraQueso, _paraLlevar);
}

public static class Programa
{
    public static void Main()
    {
        Pizza pizza = new PizzaBuilder()
            .ConTamano("grande")
            .ConMasa("fina")
            .AgregarIngrediente("jamon")
            .AgregarIngrediente("piña")
            .ConExtraQueso()
            .Build();
        Console.WriteLine(pizza);
        // Pizza grande de masa fina con jamon, piña (queso extra: True, llevar: False)
    }
}
