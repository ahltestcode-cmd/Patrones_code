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

public abstract class Estado
{
    public abstract string Nombre { get; }

    public virtual void Pagar(Pedido pedido) =>
        throw new InvalidOperationException("No se puede pagar en estado " + Nombre);

    public virtual void Enviar(Pedido pedido) =>
        throw new InvalidOperationException("No se puede enviar en estado " + Nombre);
}

public class Nuevo : Estado
{
    public override string Nombre => "nuevo";
    public override void Pagar(Pedido pedido) => pedido.CambiarEstado(new Pagado());
}

public class Pagado : Estado
{
    public override string Nombre => "pagado";
    public override void Enviar(Pedido pedido) => pedido.CambiarEstado(new Enviado());
}

public class Enviado : Estado
{
    public override string Nombre => "enviado";
}

public class Pedido
{
    private readonly IDescuento _descuento;
    private Estado _estado = new Nuevo();
    public decimal Base { get; }
    public string Estado => _estado.Nombre;

    public Pedido(decimal baseImporte, IDescuento? descuento = null)
    {
        Base = baseImporte;
        _descuento = descuento ?? new SinDescuento();
    }

    public void CambiarEstado(Estado estado) => _estado = estado;

    public virtual decimal Extras() => 0m;

    public decimal Total() => _descuento.Aplicar(Base + Extras());

    public void Pagar() => _estado.Pagar(this);

    public void Enviar() => _estado.Enviar(this);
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
