using System;

class Programa
{
    static double PrecioFinal(double precio, string tipoCliente)
    {
        switch (tipoCliente)
        {
            case "normal":   return precio;
            case "vip":      return precio * 0.90; // 10 % de descuento
            case "empleado": return precio * 0.70; // 30 % de descuento
            default: throw new ArgumentException("Tipo desconocido");
        }
    }

    static void Main()
    {
        Console.WriteLine(PrecioFinal(100, "vip"));      // 90
        Console.WriteLine(PrecioFinal(100, "empleado")); // 70
    }
}
