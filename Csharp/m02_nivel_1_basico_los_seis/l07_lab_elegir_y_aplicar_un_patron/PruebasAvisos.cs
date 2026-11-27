namespace Lab;

public static class PruebasAvisos
{
    private class Espia : IObservador
    {
        public List<(string, int)> Recibidos { get; } = new();
        public void Actualizar(string producto, int cantidad) => Recibidos.Add((producto, cantidad));
    }

    public static void Ejecutar()
    {
        var inventario = new Inventario();
        var a = new Espia();
        var b = new Espia();
        inventario.Suscribir(a);
        inventario.Suscribir(b);
        inventario.EstablecerStock("lapiz", 5);
        Comprobar.Igual(1, a.Recibidos.Count, "a recibe el aviso");
        Comprobar.Igual(1, b.Recibidos.Count, "b recibe el aviso");

        inventario.Cancelar(a);
        inventario.EstablecerStock("lapiz", 6);
        Comprobar.Igual(1, a.Recibidos.Count, "a cancelado no recibe");
        Comprobar.Igual(2, b.Recibidos.Count, "b sigue recibiendo");

        var otro = new Inventario();
        var alerta = new AlertaStockBajo(3);
        otro.Suscribir(alerta);
        otro.EstablecerStock("lapiz", 10);
        otro.EstablecerStock("goma", 2);
        Comprobar.Igual(1, alerta.Alertas.Count, "solo una alerta");
        Comprobar.Igual("Stock bajo de goma: 2", alerta.Alertas[0], "texto de alerta");

        Console.WriteLine("OK avisos");
    }
}
