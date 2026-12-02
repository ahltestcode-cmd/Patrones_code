namespace Pedidos;

public class Pedido
{
    public decimal Base { get; }
    public string Cliente { get; }
    public string Estado { get; private set; } = "nuevo";

    public Pedido(decimal baseImporte, string cliente = "normal")
    {
        Base = baseImporte;
        Cliente = cliente;
    }

    public virtual decimal Extras() => 0m;

    public decimal Total()
    {
        decimal bruto = Base + Extras();
        if (Cliente == "vip") return bruto * 0.9m;
        else if (Cliente == "empleado") return bruto * 0.8m;
        return bruto;
    }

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
    public PedidoRegalo(decimal b, string c = "normal") : base(b, c) { }
    public override decimal Extras() => 3m;
}

public class PedidoExpress : Pedido
{
    public PedidoExpress(decimal b, string c = "normal") : base(b, c) { }
    public override decimal Extras() => 5m;
}

public class PedidoRegaloExpress : Pedido
{
    public PedidoRegaloExpress(decimal b, string c = "normal") : base(b, c) { }
    public override decimal Extras() => 8m;
}
