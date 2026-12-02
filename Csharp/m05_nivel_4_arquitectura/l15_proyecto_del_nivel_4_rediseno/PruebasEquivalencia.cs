namespace Pedidos;

public static class PruebasEquivalencia
{
    public static void Ejecutar()
    {
        var casos = new List<(string Cliente, string Tipo, List<(string, double, int)> Lineas)>
        {
            ("Ana", "vip", new List<(string, double, int)> { ("lapiz", 2.5, 4) }),
            ("Luis", "empleado", new List<(string, double, int)> { ("cuaderno", 3.2, 3), ("goma", 0.5, 2) }),
            ("Eva", "normal", new List<(string, double, int)> { ("regla", 1.99, 3) })
        };
        foreach (var caso in casos)
        {
            var vieja = Comprobador.Temporal();
            var nueva = Comprobador.Temporal();
            var esperado = Legacy.Procesar(caso.Cliente, caso.Tipo, caso.Lineas, vieja);
            var lineasNuevas = caso.Lineas.Select(l => new Linea(l.Item1, l.Item2, l.Item3)).ToList();
            var pedido = Composicion.Construir(nueva).Crear(caso.Cliente, caso.Tipo, lineasNuevas);
            var mismoArchivo = File.ReadAllText(nueva) == File.ReadAllText(vieja);
            Comprobador.Comprobar($"equivalencia {caso.Cliente}", pedido.Total == esperado && mismoArchivo);
        }
        var lineaSuelta = new List<Linea> { new Linea("a", 1.0, 1) };
        Comprobador.Comprobar("ambos fallan con tipo desconocido",
            Comprobador.Lanza(() => Legacy.Procesar("Ana", "premium", new List<(string, double, int)> { ("a", 1.0, 1) }, Comprobador.Temporal()))
            && Comprobador.Lanza(() => Composicion.Construir(Comprobador.Temporal()).Crear("Ana", "premium", lineaSuelta)));
    }
}
