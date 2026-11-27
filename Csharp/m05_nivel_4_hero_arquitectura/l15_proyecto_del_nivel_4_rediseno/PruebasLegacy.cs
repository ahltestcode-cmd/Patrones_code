namespace Pedidos;

public static class PruebasLegacy
{
    private static List<(string, double, int)> Lapiz() => new() { ("lapiz", 2.5, 4) };

    public static void Ejecutar()
    {
        var ruta = Comprobador.Temporal();
        Comprobador.Comprobar("legacy normal", Legacy.Procesar("Ana", "normal", Lapiz(), ruta) == 10.0);
        Comprobador.Comprobar("legacy vip", Legacy.Procesar("Ana", "vip", Lapiz(), ruta) == 9.0);
        Comprobador.Comprobar("legacy empleado", Legacy.Procesar("Ana", "empleado", Lapiz(), ruta) == 8.0);
        Comprobador.Comprobar("legacy archivo", File.ReadAllText(ruta) == "Ana;normal;10.00\nAna;vip;9.00\nAna;empleado;8.00\n");
        Comprobador.Comprobar("legacy tipo desconocido", Comprobador.Lanza(() => Legacy.Procesar("Ana", "premium", Lapiz(), ruta)));
        Comprobador.Comprobar("legacy vacio", Comprobador.Lanza(() => Legacy.Procesar("Ana", "normal", new List<(string, double, int)>(), ruta)));
    }
}
