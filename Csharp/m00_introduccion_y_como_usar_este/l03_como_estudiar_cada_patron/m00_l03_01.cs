// Código SIN patrón: cada tipo de cliente nuevo obliga a editar este método.
using System;

class Programa
{
    static double PrecioFinal(double precio, string tipo)
    {
        if (tipo == "normal") return precio;
        if (tipo == "vip") return precio * 0.9;
        throw new ArgumentException("tipo desconocido");
    }

    static void Main()
    {
        Console.WriteLine(PrecioFinal(100, "vip")); // 90
    }
}
