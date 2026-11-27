namespace Tienda;

public class RepositorioMemoria : IRepositorioPedidos
{
    private readonly List<(string Cliente, double Total)> _pedidos = new();

    public void Agregar(string cliente, double total) => _pedidos.Add((cliente, total));

    public IReadOnlyList<(string Cliente, double Total)> Listar() => _pedidos.ToList();
}

public class NotificadorMemoria : INotificador
{
    public List<string> Mensajes { get; } = new();

    public void Avisar(string mensaje) => Mensajes.Add(mensaje);
}
