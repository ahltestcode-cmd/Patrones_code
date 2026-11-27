namespace Lab;

public interface IDescuento
{
    decimal Aplicar(decimal importe);
}

public class SinDescuento : IDescuento
{
    public decimal Aplicar(decimal importe) => importe;
}

public class Porcentaje : IDescuento
{
    private readonly decimal _porcentaje;
    public Porcentaje(decimal porcentaje) => _porcentaje = porcentaje;
    public decimal Aplicar(decimal importe) => importe * (1 - _porcentaje / 100m);
}

public class Fijo : IDescuento
{
    private readonly decimal _cantidad;
    public Fijo(decimal cantidad) => _cantidad = cantidad;
    public decimal Aplicar(decimal importe) => Math.Max(0m, importe - _cantidad);
}

public class Carrito
{
    private IDescuento _descuento;
    private readonly List<decimal> _precios = new();

    public Carrito(IDescuento descuento) => _descuento = descuento;

    public void Anadir(decimal precio) => _precios.Add(precio);
    public void CambiarDescuento(IDescuento descuento) => _descuento = descuento;
    public decimal Total() => _descuento.Aplicar(_precios.Sum());
}
