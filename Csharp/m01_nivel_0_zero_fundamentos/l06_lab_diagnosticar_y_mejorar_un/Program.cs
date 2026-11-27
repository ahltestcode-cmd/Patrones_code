using System.Globalization;

var descuentos = new Dictionary<string, IDescuento>
{
    ["normal"] = new SinDescuento(),
    ["vip"] = new DescuentoVip(),
    ["empleado"] = new DescuentoEmpleado(),
};
var gestor = new GestorFacturas(new CalculadoraTotal(descuentos), new SalidaConsola());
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

public interface ISalida
{
    void Escribir(string texto);
}

public class SalidaConsola : ISalida
{
    public void Escribir(string texto) => Console.WriteLine(texto);
}

public class SalidaMemoria : ISalida
{
    public List<string> Mensajes { get; } = new();
    public void Escribir(string texto) => Mensajes.Add(texto);
}

public class CalculadoraTotal
{
    private readonly IReadOnlyDictionary<string, IDescuento> _descuentos;

    public CalculadoraTotal(IReadOnlyDictionary<string, IDescuento> descuentos)
    {
        _descuentos = descuentos;
    }

    public double Calcular(List<(double Precio, int Cantidad)> lineas, string tipoCliente)
    {
        if (!_descuentos.TryGetValue(tipoCliente, out var descuento))
            throw new ArgumentException("Tipo de cliente desconocido");
        return descuento.Aplicar(lineas.Sum(l => l.Precio * l.Cantidad));
    }
}

public class GestorFacturas
{
    private readonly CalculadoraTotal _calculadora;
    private readonly ISalida _salida;

    public GestorFacturas(CalculadoraTotal calculadora, ISalida salida)
    {
        _calculadora = calculadora;
        _salida = salida;
    }

    public double Procesar(List<(double Precio, int Cantidad)> lineas, string tipoCliente)
    {
        double total = _calculadora.Calcular(lineas, tipoCliente);
        _salida.Escribir("Total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        return total;
    }
}
