using System.Globalization;

namespace Pedidos;

public record Linea(string Nombre, double Precio, int Cantidad);

public record Pedido(int Id, string Cliente, string Tipo, double Total);

public static class Dinero
{
    public static string Formato(double valor) => valor.ToString("F2", CultureInfo.InvariantCulture);
}

public interface IDescuento
{
    double Aplicar(double bruto);
}

public class SinDescuento : IDescuento
{
    public double Aplicar(double bruto) => bruto;
}

public class DescuentoPorcentual : IDescuento
{
    private readonly double _factor;

    public DescuentoPorcentual(double factor) => _factor = factor;

    public double Aplicar(double bruto) => bruto * _factor;
}

public interface IRepositorioPedidos
{
    void Agregar(Pedido pedido);
    IReadOnlyList<Pedido> Listar();
}

public interface INotificador
{
    void Avisar(string mensaje);
}

public class PedidoServicio
{
    private readonly IRepositorioPedidos _repositorio;
    private readonly INotificador _notificador;
    private readonly IReadOnlyDictionary<string, IDescuento> _descuentos;

    public PedidoServicio(IRepositorioPedidos repositorio, INotificador notificador, IReadOnlyDictionary<string, IDescuento> descuentos)
    {
        _repositorio = repositorio;
        _notificador = notificador;
        _descuentos = descuentos;
    }

    public Pedido Crear(string cliente, string tipo, IReadOnlyList<Linea> lineas)
    {
        if (lineas.Count == 0) throw new ArgumentException("pedido vacio");
        if (!_descuentos.TryGetValue(tipo, out var descuento)) throw new ArgumentException("tipo desconocido: " + tipo);
        double bruto = 0;
        foreach (var linea in lineas) bruto += linea.Precio * linea.Cantidad;
        var total = Math.Round(descuento.Aplicar(bruto), 2);
        var pedido = new Pedido(_repositorio.Listar().Count + 1, cliente, tipo, total);
        _repositorio.Agregar(pedido);
        _notificador.Avisar($"Pedido de {cliente}: {Dinero.Formato(total)}");
        return pedido;
    }

    public IReadOnlyList<Pedido> Listar() => _repositorio.Listar();
}
