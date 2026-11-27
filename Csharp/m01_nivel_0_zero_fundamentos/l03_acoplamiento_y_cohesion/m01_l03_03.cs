using System;

class Utilidades
{
    public double CalcularIva(double importe) => importe * 0.21;

    public string FormatearFecha(int dia, int mes, int anio) =>
        $"{dia:00}/{mes:00}/{anio}";

    public bool ValidarEmail(string texto) => texto.Contains("@");
}

class Program
{
    static void Main()
    {
        var u = new Utilidades();
        Console.WriteLine(u.CalcularIva(100));            // 21
        Console.WriteLine(u.FormatearFecha(5, 3, 2026));  // 05/03/2026
        Console.WriteLine(u.ValidarEmail("a@b.com"));     // True
    }
}
