namespace Pedidos;

public static class PruebasAdaptadores
{
    public static void Ejecutar()
    {
        var fabricas = new Dictionary<string, Func<IRepositorioPedidos>>
        {
            ["memoria"] = () => new RepositorioMemoria(),
            ["archivo"] = () => new RepositorioArchivo(Comprobador.Temporal())
        };
        var ana = new Pedido(1, "Ana", "vip", 9.0);
        foreach (var (nombre, fabrica) in fabricas)
        {
            var repo = fabrica();
            Comprobador.Comprobar($"{nombre}: vacio", repo.Listar().Count == 0);
            repo.Agregar(ana);
            var antes = repo.Listar();
            Comprobador.Comprobar($"{nombre}: agregar y listar", antes.Count == 1 && antes[0] == ana);
            repo.Agregar(new Pedido(2, "Luis", "normal", 5.0));
            Comprobador.Comprobar($"{nombre}: listar devuelve copia", antes.Count == 1 && repo.Listar().Count == 2);
        }

        var ruta = Comprobador.Temporal();
        new RepositorioArchivo(ruta).Agregar(ana);
        Comprobador.Comprobar("archivo persiste entre instancias", new RepositorioArchivo(ruta).Listar()[0] == ana);

        var heredado = Comprobador.Temporal();
        File.WriteAllText(heredado, "Ana;vip;9.00\n");
        Comprobador.Comprobar("archivo lee formato heredado", new RepositorioArchivo(heredado).Listar()[0] == ana);
    }
}
