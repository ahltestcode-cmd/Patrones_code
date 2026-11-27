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

public interface IServicio
{
    decimal Coste();
    string Descripcion();
}

public class Articulos : IServicio
{
    private readonly decimal _importe;
    public Articulos(decimal importe) => _importe = importe;
    public decimal Coste() => _importe;
    public string Descripcion() => "articulos";
}

public class Regalo : IServicio
{
    private readonly IServicio _interior;
    public Regalo(IServicio interior) => _interior = interior;
    public decimal Coste() => _interior.Coste() + 3m;
    public string Descripcion() => _interior.Descripcion() + " + regalo";
}

public class Express : IServicio
{
    private readonly IServicio _interior;
    public Express(IServicio interior) => _interior = interior;
    public decimal Coste() => _interior.Coste() + 5m;
    public string Descripcion() => _interior.Descripcion() + " + express";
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
    private readonly IServicio _servicio;
    private readonly IDescuento _descuento;
    private Estado _estado = new Nuevo();
    public string Estado => _estado.Nombre;

    public Pedido(IServicio servicio, IDescuento? descuento = null)
    {
        _servicio = servicio;
        _descuento = descuento ?? new SinDescuento();
    }

    public void CambiarEstado(Estado estado) => _estado = estado;

    public decimal Total() => _descuento.Aplicar(_servicio.Coste());

    public void Pagar() => _estado.Pagar(this);

    public void Enviar() => _estado.Enviar(this);
}
