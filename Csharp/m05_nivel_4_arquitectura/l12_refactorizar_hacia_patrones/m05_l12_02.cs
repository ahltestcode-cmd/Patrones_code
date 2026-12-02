using System;

public static class PruebasPrecios
{
    static void Igual(double esperado, double real)
    {
        if (esperado != real)
            throw new Exception($"Esperado {esperado}, obtenido {real}");
    }

    public static void Probar()
    {
        Igual(100, Precios.PrecioFinal(100, "normal"));
        Igual(80, Precios.PrecioFinal(100, "vip"));
        Igual(50, Precios.PrecioFinal(100, "empleado"));
        try
        {
            Precios.PrecioFinal(100, "otro");
            throw new Exception("Debía lanzar ArgumentException");
        }
        catch (ArgumentException) { }
        Console.WriteLine("Todo en verde");
    }
}
