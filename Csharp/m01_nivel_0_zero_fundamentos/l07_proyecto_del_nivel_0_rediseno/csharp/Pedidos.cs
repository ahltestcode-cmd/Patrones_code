namespace Pedidos;

public class LineaPedido
{
    public string Nombre { get; }
    public decimal Precio { get; }
    public int Cantidad { get; }

    public LineaPedido(string nombre, decimal precio, int cantidad)
    {
        if (precio < 0) throw new ArgumentException("El precio no puede ser negativo");
        if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero");
        Nombre = nombre;
        Precio = precio;
        Cantidad = cantidad;
    }

    public decimal Importe => Precio * Cantidad;
}

public class Pedido
{
    private readonly List<LineaPedido> _lineas = new();

    public void Agregar(LineaPedido linea) => _lineas.Add(linea);

    public IReadOnlyList<LineaPedido> Lineas => _lineas;

    public decimal Subtotal => _lineas.Sum(l => l.Importe);
}

public interface IDescuento
{
    decimal Aplicar(decimal subtotal);
}

public class SinDescuento : IDescuento
{
    public decimal Aplicar(decimal subtotal) => subtotal;
}

public class DescuentoCliente : IDescuento
{
    public decimal Aplicar(decimal subtotal) => subtotal * 0.9m;
}

public class DescuentoVolumen : IDescuento
{
    public decimal Aplicar(decimal subtotal) => subtotal > 100 ? subtotal - 20 : subtotal;
}

public interface IMetodoPago
{
    string Cobrar(decimal importe);
}

public class PagoTarjeta : IMetodoPago
{
    public string Cobrar(decimal importe) => $"Cobrado con tarjeta: {importe.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}";
}

public class PagoEfectivo : IMetodoPago
{
    public string Cobrar(decimal importe) => $"Cobrado en efectivo: {importe.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}";
}

public class GeneradorRecibo
{
    public string Generar(Pedido pedido, decimal total)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var filas = pedido.Lineas.Select(l => $"{l.Cantidad} x {l.Nombre}: {l.Importe.ToString("F2", inv)}").ToList();
        filas.Add($"Total: {total.ToString("F2", inv)}");
        return string.Join("\n", filas);
    }
}

public interface ISalida
{
    void Mostrar(string texto);
}

public class SalidaConsola : ISalida
{
    public void Mostrar(string texto) => Console.WriteLine(texto);
}

public class SalidaMemoria : ISalida
{
    public List<string> Mensajes { get; } = new();

    public void Mostrar(string texto) => Mensajes.Add(texto);
}

public class ServicioPedidos
{
    private readonly IDescuento _descuento;
    private readonly IMetodoPago _pago;
    private readonly GeneradorRecibo _generador;
    private readonly ISalida _salida;

    public ServicioPedidos(IDescuento descuento, IMetodoPago pago,
                           GeneradorRecibo generador, ISalida salida)
    {
        _descuento = descuento;
        _pago = pago;
        _generador = generador;
        _salida = salida;
    }

    public decimal Procesar(Pedido pedido)
    {
        var total = _descuento.Aplicar(pedido.Subtotal);
        _salida.Mostrar(_pago.Cobrar(total));
        _salida.Mostrar(_generador.Generar(pedido, total));
        return total;
    }
}
