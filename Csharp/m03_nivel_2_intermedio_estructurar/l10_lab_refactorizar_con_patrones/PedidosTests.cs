using Pedidos;
using Xunit;

public class PedidosTests
{
    private class MitadFalsa : IDescuento
    {
        public decimal Aplicar(decimal importe) => importe / 2;
    }

    [Fact]
    public void TotalSinDescuento() =>
        Assert.Equal(100m, new Pedido(new Articulos(100m)).Total());

    [Fact]
    public void TotalVipConExtras()
    {
        var pedido = new Pedido(new Regalo(new Express(new Articulos(100m))), new DescuentoVip());
        Assert.Equal(97.2m, pedido.Total());
    }

    [Fact]
    public void TotalEmpleado() =>
        Assert.Equal(80m, new Pedido(new Articulos(100m), new DescuentoEmpleado()).Total());

    [Fact]
    public void PedidoDelegaEnLaEstrategia() =>
        Assert.Equal(50m, new Pedido(new Articulos(100m), new MitadFalsa()).Total());

    [Fact]
    public void DescripcionDeExtrasApilados()
    {
        var servicio = new Regalo(new Express(new Articulos(100m)));
        Assert.Equal("articulos + express + regalo", servicio.Descripcion());
    }

    [Fact]
    public void FlujoPagarEnviar()
    {
        var p = new Pedido(new Articulos(100m));
        p.Pagar();
        p.Enviar();
        Assert.Equal("enviado", p.Estado);
    }

    [Fact]
    public void NoEnviarSinPagar()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => new Pedido(new Articulos(100m)).Enviar());
        Assert.Contains("estado nuevo", ex.Message);
    }

    [Fact]
    public void NoPagarDosVeces()
    {
        var p = new Pedido(new Articulos(100m));
        p.Pagar();
        Assert.Throws<InvalidOperationException>(() => p.Pagar());
    }

    [Fact]
    public void NoPagarEnviado()
    {
        var p = new Pedido(new Articulos(100m));
        p.Pagar();
        p.Enviar();
        var ex = Assert.Throws<InvalidOperationException>(() => p.Pagar());
        Assert.Contains("enviado", ex.Message);
    }
}
