namespace Pedidos;

public static class Composicion
{
    public static PedidoServicio Construir(string ruta)
    {
        var descuentos = new Dictionary<string, IDescuento>
        {
            ["normal"] = new SinDescuento(),
            ["vip"] = new DescuentoPorcentual(0.90),
            ["empleado"] = new DescuentoPorcentual(0.80)
        };
        return new PedidoServicio(new RepositorioArchivo(ruta), new NotificadorConsola(), descuentos);
    }
}
