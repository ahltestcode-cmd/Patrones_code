public class Pedido
{
    private readonly double _precio;
    private readonly IDescuento _descuento;

    public Pedido(double precio, IDescuento descuento)
    {
        _precio = precio;
        _descuento = descuento;
    }

    public double Total() => _descuento.Aplicar(_precio);
}

// Uso: new Pedido(100, new DescuentoVip()).Total()  -> 80
