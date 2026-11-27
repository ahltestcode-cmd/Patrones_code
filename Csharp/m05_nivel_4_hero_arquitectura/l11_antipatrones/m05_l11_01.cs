using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GestorPedidos
{
    private readonly List<(string Nombre, double Precio)> _lineas = new();

    public void Agregar(string nombre, double precio) => _lineas.Add((nombre, precio));

    public double Total() => _lineas.Sum(l => l.Precio);

    public string Recibo()
    {
        var texto = string.Join("\n", _lineas.Select(l => $"{l.Nombre}: {l.Precio:F2}"));
        return texto + $"\nTOTAL: {Total():F2}";
    }

    public void Guardar(string ruta) => File.WriteAllText(ruta, Recibo());

    public void Avisar(string correo) => Console.WriteLine($"Enviando recibo a {correo}");
}

public static class Programa
{
    public static void Main()
    {
        var g = new GestorPedidos();
        g.Agregar("Libro", 12.5);
        g.Agregar("Lápiz", 1.5);
        Console.WriteLine(g.Recibo());
        // Libro: 12.50
        // Lápiz: 1.50
        // TOTAL: 14.00
    }
}
