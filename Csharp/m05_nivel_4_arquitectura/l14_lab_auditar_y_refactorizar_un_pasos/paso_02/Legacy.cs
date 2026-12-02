using System.Globalization;

namespace Tienda;

public class Registro
{
    private static Registro? _instancia;

    public List<(string Cliente, double Total)> Pedidos { get; } = new();
    public List<string> Mensajes { get; } = new();

    public static Registro Obtener()
    {
        _instancia ??= new Registro();
        return _instancia;
    }

    public static void Reiniciar()
    {
        _instancia = null;
    }
}

public class GestorTienda
{
    private readonly Dictionary<string, IPoliticaDescuento> _politicas = Politicas.PorDefecto();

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
        var registro = Registro.Obtener();
        registro.Pedidos.Add((cliente, total));
        registro.Mensajes.Add($"Pedido de {cliente}: {total.ToString("F2", CultureInfo.InvariantCulture)}");
        return total;
    }
}
