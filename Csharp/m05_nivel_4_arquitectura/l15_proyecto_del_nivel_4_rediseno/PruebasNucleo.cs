namespace Pedidos;

public static class PruebasNucleo
{
    private class RepoEspia : IRepositorioPedidos
    {
        public List<Pedido> Guardados { get; } = new();

        public void Agregar(Pedido pedido) => Guardados.Add(pedido);

        public IReadOnlyList<Pedido> Listar() => Guardados.ToList();
    }

    private class NotificadorEspia : INotificador
    {
        public List<string> Mensajes { get; } = new();

        public void Avisar(string mensaje) => Mensajes.Add(mensaje);
    }

    private static PedidoServicio Montar(RepoEspia repo, NotificadorEspia notificador)
    {
        var descuentos = new Dictionary<string, IDescuento>
        {
            ["normal"] = new SinDescuento(),
            ["vip"] = new DescuentoPorcentual(0.90)
        };
        return new PedidoServicio(repo, notificador, descuentos);
    }

    private static List<Linea> Lapiz() => new() { new Linea("lapiz", 2.5, 4) };

    public static void Ejecutar()
    {
        Comprobador.Comprobar("sin descuento", new SinDescuento().Aplicar(10.0) == 10.0);
        Comprobador.Comprobar("descuento porcentual", new DescuentoPorcentual(0.90).Aplicar(10.0) == 9.0);

        var repo = new RepoEspia();
        var notificador = new NotificadorEspia();
        var servicio = Montar(repo, notificador);
        var pedido = servicio.Crear("Ana", "vip", Lapiz());
        Comprobador.Comprobar("servicio total vip", pedido.Total == 9.0 && repo.Guardados.Count == 1);
        Comprobador.Comprobar("servicio avisa una vez", notificador.Mensajes.SequenceEqual(new[] { "Pedido de Ana: 9.00" }));
        var otro = servicio.Crear("Luis", "normal", Lapiz());
        Comprobador.Comprobar("servicio ids correlativos", pedido.Id == 1 && otro.Id == 2);

        var repo2 = new RepoEspia();
        var notificador2 = new NotificadorEspia();
        var servicio2 = Montar(repo2, notificador2);
        Comprobador.Comprobar("servicio vacio lanza", Comprobador.Lanza(() => servicio2.Crear("Ana", "normal", new List<Linea>())));
        Comprobador.Comprobar("servicio tipo desconocido lanza", Comprobador.Lanza(() => servicio2.Crear("Ana", "premium", Lapiz())));
        Comprobador.Comprobar("errores no guardan ni avisan", repo2.Guardados.Count == 0 && notificador2.Mensajes.Count == 0);
    }
}
