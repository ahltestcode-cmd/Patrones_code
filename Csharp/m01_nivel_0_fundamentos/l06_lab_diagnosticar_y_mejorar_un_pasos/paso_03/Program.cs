using System.Globalization;

var gestor = new GestorFacturas();
gestor.Procesar(new List<(double, int)> { (50, 2) }, "vip");

public interface IDescuento
{
    double Aplicar(double total);
}

public class SinDescuento : IDescuento
{
    public double Aplicar(double total) => total;
}

public class DescuentoVip : IDescuento
{
    public double Aplicar(double total) => total * 0.90;
}

public class DescuentoEmpleado : IDescuento
{
    public double Aplicar(double total) => total * 0.80;
}

public class GestorFacturas
{
    private static readonly Dictionary<string, IDescuento> Descuentos = new()
    {
        ["normal"] = new SinDescuento(),
        ["vip"] = new DescuentoVip(),
        ["empleado"] = new DescuentoEmpleado(),
    };

    public double Procesar(List<(double Precio, int Cantidad)> lineas, string tipoCliente)
    {
        if (!Descuentos.TryGetValue(tipoCliente, out var descuento))
            throw new ArgumentException("Tipo de cliente desconocido");
        double total = descuento.Aplicar(lineas.Sum(l => l.Precio * l.Cantidad));
        Console.WriteLine("Total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        return total;
    }
}
