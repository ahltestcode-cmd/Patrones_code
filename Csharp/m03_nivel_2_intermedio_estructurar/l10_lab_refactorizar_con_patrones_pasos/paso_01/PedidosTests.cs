using Pedidos;
using Xunit;

public class PedidosTests
{
    [Fact]
    public void TotalNormal() => Assert.Equal(100m, new Pedido(100m).Total());

    [Fact]
    public void TotalVipRegaloExpress() =>
        Assert.Equal(97.2m, new PedidoRegaloExpress(100m, "vip").Total());

    [Fact]
    public void TotalEmpleado() => Assert.Equal(80m, new Pedido(100m, "empleado").Total());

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
}
