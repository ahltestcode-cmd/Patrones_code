using System;

class Programa
{
    static double PrecioFinal(double importe, string tipo)
    {
        if (tipo == "normal") return importe;
        else if (tipo == "vip") return importe * 0.9;
        else if (tipo == "black_friday") return importe * 0.7;
        throw new ArgumentException("tipo desconocido");
    }

    static void Main()
    {
        Console.WriteLine(PrecioFinal(100, "vip")); // 90
    }
}
