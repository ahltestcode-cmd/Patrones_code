using System;
using System.Linq;

class Factura
{
    private readonly int[] importes;
    public Factura(int[] importes) { this.importes = importes; }

    public int Total() => importes.Sum();

    public void Imprimir() // presentación mezclada con negocio
    {
        Console.WriteLine($"TOTAL: {Total()} EUR");
    }
}

class Program
{
    static void Main() => new Factura(new[] { 10, 20 }).Imprimir(); // TOTAL: 30 EUR
}
