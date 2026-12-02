using System.Globalization;

namespace Pedidos;

public class RepositorioMemoria : IRepositorioPedidos
{
    private readonly List<Pedido> _pedidos = new();

    public void Agregar(Pedido pedido) => _pedidos.Add(pedido);

    public IReadOnlyList<Pedido> Listar() => _pedidos.ToList();
}

public class RepositorioArchivo : IRepositorioPedidos
{
    private readonly string _ruta;

    public RepositorioArchivo(string ruta) => _ruta = ruta;

    public void Agregar(Pedido pedido) =>
        File.AppendAllText(_ruta, $"{pedido.Cliente};{pedido.Tipo};{Dinero.Formato(pedido.Total)}\n");

    public IReadOnlyList<Pedido> Listar()
    {
        var pedidos = new List<Pedido>();
        if (!File.Exists(_ruta)) return pedidos;
        var lineas = File.ReadAllLines(_ruta).Where(linea => linea.Length > 0).ToList();
        for (var i = 0; i < lineas.Count; i++)
        {
            var partes = lineas[i].Split(';');
            pedidos.Add(new Pedido(i + 1, partes[0], partes[1], double.Parse(partes[2], CultureInfo.InvariantCulture)));
        }
        return pedidos;
    }
}

public class NotificadorConsola : INotificador
{
    public void Avisar(string mensaje) => Console.WriteLine(mensaje);
}
