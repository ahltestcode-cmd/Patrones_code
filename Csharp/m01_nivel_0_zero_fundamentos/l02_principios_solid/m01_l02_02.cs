using System;
using System.Linq;

class Factura
{
    private readonly int[] importes;
    public Factura(int[] importes) { this.importes = importes; }
    public int Total() => importes.Sum();
}

class ImpresorFactura
{
    public void Imprimir(Factura f) => Console.WriteLine($"TOTAL: {f.Total()} EUR");
}

class Program
{
    static void Main() =>
        new ImpresorFactura().Imprimir(new Factura(new[] { 10, 20 })); // TOTAL: 30 EUR
}
