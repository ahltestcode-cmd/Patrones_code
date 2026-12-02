using System;

public static class Programa
{
    private const int PrecioUnitario = 10;

    private static double Descuento(bool clienteVip, string cupon)
    {
        double baseDto = clienteVip ? 0.1 : 0.0;
        double extra = cupon == "EXTRA" ? 0.2 : 0.0;
        return baseDto + extra;
    }

    public static double Procesar(int cantidad, bool clienteVip, string cupon)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser positiva");
        return cantidad * PrecioUnitario * (1 - Descuento(clienteVip, cupon));
    }

    public static void Main() => Console.WriteLine(Procesar(2, true, "EXTRA")); // 14
}
