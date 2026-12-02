using System.Globalization;

var gestor = new GestorFacturas();
gestor.Procesar(new List<(double, int)> { (50, 2) }, "vip");

public class GestorFacturas
{
    public double Procesar(List<(double Precio, int Cantidad)> lineas, string tipoCliente)
    {
        double total = lineas.Sum(l => l.Precio * l.Cantidad);
        if (tipoCliente == "vip") total *= 0.90;
        else if (tipoCliente == "empleado") total *= 0.80;
        else if (tipoCliente == "normal") { }
        else throw new ArgumentException("Tipo de cliente desconocido");
        Console.WriteLine("Total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        return total;
    }
}
