using Pedidos;
using Xunit;

public class PedidosTests
{
    private class MitadFalsa : IDescuento
    {
        public decimal Aplicar(decimal importe) => importe / 2;
    }

    [Fact]
    public void TotalNormal() => Assert.Equal(100m, new Pedido(100m).Total());

    [Fact]
    public void TotalVipRegaloExpress() =>
        Assert.Equal(97.2m, new PedidoRegaloExpress(100m, new DescuentoVip()).Total());

    [Fact]
    public void TotalEmpleado() =>
        Assert.Equal(80m, new Pedido(100m, new DescuentoEmpleado()).Total());

    [Fact]
    public void PedidoDelegaEnLaEstrategia() =>
        Assert.Equal(50m, new Pedido(100m, new MitadFalsa()).Total());

    [Fact]
    public void FlujoPagarEnviar()
    {
        var p = new Pedido(100m);
        p.Pagar();
        p.Enviar();
        Assert.Equal("enviado", p.Estado);
    }

    [Fact]
    public void NoEnviarSinPagar() =>
        Assert.Throws<InvalidOperationException>(() => new Pedido(100m).Enviar());

    [Fact]
    public void NoPagarDosVeces()
    {
        var p = new Pedido(100m);
        p.Pagar();
        Assert.Throws<InvalidOperationException>(() => p.Pagar());
    }
}
