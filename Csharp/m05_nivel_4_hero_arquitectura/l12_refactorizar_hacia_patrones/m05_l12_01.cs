using System;

public static class Precios
{
    public static double PrecioFinal(double precio, string tipo)
    {
        if (tipo == "normal") return precio;
        else if (tipo == "vip") return precio * 0.8;
        else if (tipo == "empleado") return precio * 0.5;
        else throw new ArgumentException($"Tipo desconocido: {tipo}");
    }
}

public class Programa
{
    public static void Main()
    {
        Console.WriteLine(Precios.PrecioFinal(100, "vip")); // 80
    }
}
