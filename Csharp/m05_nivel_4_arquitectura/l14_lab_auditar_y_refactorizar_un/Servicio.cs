using System.Globalization;

namespace Tienda;

public interface IRepositorioPedidos
{
    void Agregar(string cliente, double total);
    IReadOnlyList<(string Cliente, double Total)> Listar();
}

public interface INotificador
{
    void Avisar(string mensaje);
}

public class ServicioPedidos
{
    private readonly IDictionary<string, IPoliticaDescuento> _politicas;
    private readonly IRepositorioPedidos _repositorio;
    private readonly INotificador _notificador;

    public ServicioPedidos(
        IDictionary<string, IPoliticaDescuento> politicas,
        IRepositorioPedidos repositorio,
        INotificador notificador)
    {
        _politicas = politicas;
        _repositorio = repositorio;
        _notificador = notificador;
    }

    public double Procesar(string cliente, double importe)
    {
        if (importe <= 0)
        {
            throw new ArgumentException("importe invalido");
        }
        if (!_politicas.TryGetValue(cliente, out var politica))
        {
            throw new ArgumentException("cliente desconocido");
        }
        var total = Math.Round(importe * (1 - politica.Descuento(importe)), 2);
        _repositorio.Agregar(cliente, total);
        _notificador.Avisar($"Pedido de {cliente}: {total.ToString("F2", CultureInfo.InvariantCulture)}");
        return total;
    }
}
