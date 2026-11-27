using System;
using System.Linq;

class Informe
{
    public void Generar()
    {
        int[] ventas = { 100, 250, 50 };   // obtiene datos
        int total = ventas.Sum();          // calcula
        Console.WriteLine($"Total: {total}"); // presenta
    }
}

class Program
{
    static void Main() => new Informe().Generar(); // Total: 400
}
