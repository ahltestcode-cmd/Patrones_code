namespace Pedidos;

public interface IDescuento
{
    decimal Aplicar(decimal importe);
}

public class SinDescuento : IDescuento
{
    public decimal Aplicar(decimal importe) => importe;
}

public class DescuentoVip : IDescuento
{
    public decimal Aplicar(decimal importe) => importe * 0.9m;
}

public class DescuentoEmpleado : IDescuento
{
    public decimal Aplicar(decimal importe) => importe * 0.8m;
}

public class Pedido
{
    private readonly IDescuento _descuento;
    public decimal Base { get; }
    public string Estado { get; private set; } = "nuevo";

    public Pedido(decimal baseImporte, IDescuento? descuento = null)
    {
        Base = baseImporte;
        _descuento = descuento ?? new SinDescuento();
    }

    public virtual decimal Extras() => 0m;

    public decimal Total() => _descuento.Aplicar(Base + Extras());

    public void Pagar()
    {
        if (Estado == "nuevo") Estado = "pagado";
        else throw new InvalidOperationException("No se puede pagar en estado " + Estado);
    }

    public void Enviar()
    {
        if (Estado == "pagado") Estado = "enviado";
        else throw new InvalidOperationException("No se puede enviar en estado " + Estado);
    }
}

public class PedidoRegalo : Pedido
{
    public PedidoRegalo(decimal b, IDescuento? d = null) : base(b, d) { }
    public override decimal Extras() => 3m;
}

public class PedidoExpress : Pedido
{
    public PedidoExpress(decimal b, IDescuento? d = null) : base(b, d) { }
    public override decimal Extras() => 5m;
}

public class PedidoRegaloExpress : Pedido
{
    public PedidoRegaloExpress(decimal b, IDescuento? d = null) : base(b, d) { }
    public override decimal Extras() => 8m;
}
