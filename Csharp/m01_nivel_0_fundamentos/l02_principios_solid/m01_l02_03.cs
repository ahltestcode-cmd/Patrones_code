using System;

class Program
{
    static double Descuento(string tipo, double precio)
    {
        if (tipo == "normal") return precio;
        if (tipo == "vip") return precio * 0.9;
        return precio; // un tipo nuevo obliga a editar este método
    }
    static void Main() => Console.WriteLine(Descuento("vip", 100)); // 90
}
