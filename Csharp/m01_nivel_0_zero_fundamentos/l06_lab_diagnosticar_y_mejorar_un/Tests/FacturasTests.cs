using Xunit;

public class FacturasTests
{
    private static GestorFacturas Montar(ISalida salida)
    {
        var descuentos = new Dictionary<string, IDescuento>
        {
            ["normal"] = new SinDescuento(),
            ["vip"] = new DescuentoVip(),
            ["empleado"] = new DescuentoEmpleado(),
        };
        return new GestorFacturas(new CalculadoraTotal(descuentos), salida);
    }

    [Fact]
    public void TotalVipYMensaje()
    {
        var salida = new SalidaMemoria();
        double total = Montar(salida).Procesar(new List<(double, int)> { (50, 2) }, "vip");
        Assert.Equal(90.0, total, 5);
        Assert.Equal(new List<string> { "Total: 90.00" }, salida.Mensajes);
    }

    [Fact]
    public void ClienteDesconocidoLanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            Montar(new SalidaMemoria()).Procesar(new List<(double, int)> { (10, 1) }, "otro"));
    }

    private class DescuentoBlackFriday : IDescuento
    {
        public double Aplicar(double total) => total * 0.70;
    }

    [Fact]
    public void NuevoDescuentoSinEditarCodigoExistente()
    {
        var descuentos = new Dictionary<string, IDescuento> { ["bf"] = new DescuentoBlackFriday() };
        var gestor = new GestorFacturas(new CalculadoraTotal(descuentos), new SalidaMemoria());
        Assert.Equal(70.0, gestor.Procesar(new List<(double, int)> { (100, 1) }, "bf"), 5);
    }
}
