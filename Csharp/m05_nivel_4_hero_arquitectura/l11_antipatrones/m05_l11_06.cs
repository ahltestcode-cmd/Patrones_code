using System;

public class Configuracion
{
    public string Moneda { get; }
    public Configuracion(string moneda) => Moneda = moneda;
}

public class Facturador
{
    private readonly Configuracion _config;
    public Facturador(Configuracion config) => _config = config;
    public string Formatear(double importe) => $"{importe:F2} {_config.Moneda}";
}

public static class Programa
{
    public static void Main()
    {
        Console.WriteLine(new Facturador(new Configuracion("EUR")).Formatear(5)); // 5.00 EUR
        Console.WriteLine(new Facturador(new Configuracion("USD")).Formatear(5)); // 5.00 USD
    }
}
