using System.Globalization;

namespace Pedidos;

public static class Legacy
{
    public static double Procesar(string cliente, string tipo, List<(string Nombre, double Precio, int Cantidad)> lineas, string archivo)
    {
        if (lineas.Count == 0) throw new ArgumentException("pedido vacio");
        double total = 0;
        foreach (var linea in lineas) total += linea.Precio * linea.Cantidad;
        if (tipo == "normal") { }
        else if (tipo == "vip") total = total * 0.90;
        else if (tipo == "empleado") total = total * 0.80;
        else throw new ArgumentException("tipo desconocido: " + tipo);
        total = Math.Round(total, 2);
        var texto = total.ToString("F2", CultureInfo.InvariantCulture);
        File.AppendAllText(archivo, $"{cliente};{tipo};{texto}\n");
        Console.WriteLine($"Pedido de {cliente}: {texto}");
        return total;
    }
}
