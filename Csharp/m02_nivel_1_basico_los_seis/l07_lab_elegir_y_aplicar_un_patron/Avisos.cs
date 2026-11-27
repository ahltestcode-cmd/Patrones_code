namespace Lab;

public interface IObservador
{
    void Actualizar(string producto, int cantidad);
}

public class Inventario
{
    private readonly List<IObservador> _observadores = new();

    public void Suscribir(IObservador observador) => _observadores.Add(observador);
    public void Cancelar(IObservador observador) => _observadores.Remove(observador);

    public void EstablecerStock(string producto, int cantidad)
    {
        foreach (var observador in _observadores.ToList())
            observador.Actualizar(producto, cantidad);
    }
}

public class AlertaStockBajo : IObservador
{
    private readonly int _umbral;
    private readonly List<string> _alertas = new();

    public AlertaStockBajo(int umbral) => _umbral = umbral;
    public IReadOnlyList<string> Alertas => _alertas;

    public void Actualizar(string producto, int cantidad)
    {
        if (cantidad < _umbral)
            _alertas.Add($"Stock bajo de {producto}: {cantidad}");
    }
}
