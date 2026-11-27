using Pedidos;
using Xunit;

public class PedidosTests
{
    private static Pedido PedidoEjemplo()
    {
        var p = new Pedido();
        p.Agregar(new LineaPedido("Libro", 30m, 3));
        p.Agregar(new LineaPedido("Cuaderno", 5m, 4));
        return p;
    }

    private class DescuentoMitad : IDescuento
    {
        public decimal Aplicar(decimal subtotal) => subtotal / 2;
    }

    [Fact]
    public void LineaInvalidaLanzaError()
    {
        Assert.Throws<ArgumentException>(() => new LineaPedido("X", 10m, 0));
        Assert.Throws<ArgumentException>(() => new LineaPedido("X", -1m, 1));
    }

    [Fact]
    public void SubtotalSumaLineas() => Assert.Equal(110m, PedidoEjemplo().Subtotal);

    [Fact]
    public void DescuentosCalculanBien()
    {
        Assert.Equal(110m, new SinDescuento().Aplicar(110m));
        Assert.Equal(90m, new DescuentoCliente().Aplicar(100m));
        Assert.Equal(90m, new DescuentoVolumen().Aplicar(110m));
        Assert.Equal(50m, new DescuentoVolumen().Aplicar(50m));
    }

    [Fact]
    public void ServicioUsaSalidaEnMemoria()
    {
        var salida = new SalidaMemoria();
        var servicio = new ServicioPedidos(new DescuentoVolumen(), new PagoEfectivo(),
                                           new GeneradorRecibo(), salida);
        var total = servicio.Procesar(PedidoEjemplo());
        Assert.Equal(90m, total);
        Assert.Equal("Cobrado en efectivo: 90.00", salida.Mensajes[0]);
        Assert.Contains("Total: 90.00", salida.Mensajes[1]);
    }

    [Fact]
    public void ExtensionSinTocarElServicio()
    {
        var servicio = new ServicioPedidos(new DescuentoMitad(), new PagoEfectivo(),
                                           new GeneradorRecibo(), new SalidaMemoria());
        Assert.Equal(55m, servicio.Procesar(PedidoEjemplo()));
    }
}
