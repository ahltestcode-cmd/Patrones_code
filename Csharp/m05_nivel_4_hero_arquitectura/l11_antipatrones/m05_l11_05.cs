using System;

public sealed class Configuracion
{
    private static readonly Lazy<Configuracion> _instancia = new(() => new Configuracion());
    public static Configuracion Instancia => _instancia.Value;
    private Configuracion() { }
    public string Moneda { get; set; } = "EUR";
}

public class Facturador
{
    public string Formatear(double importe) =>
        $"{importe:F2} {Configuracion.Instancia.Moneda}"; // dependencia oculta
}

public static class Programa
{
    public static void Main()
    {
        Console.WriteLine(new Facturador().Formatear(5)); // 5.00 EUR
        Configuracion.Instancia.Moneda = "USD";
        Console.WriteLine(new Facturador().Formatear(5)); // 5.00 USD
    }
}
