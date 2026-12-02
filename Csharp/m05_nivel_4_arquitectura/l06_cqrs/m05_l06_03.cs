using System;
using System.Collections.Generic;
using System.Linq;

record ResumenProducto(string Nombre, string PrecioTexto);

record ListarProductos(double PrecioMaximo = double.MaxValue);

record BuscarProducto(int Id);

class ManejadorConsultas
{
    private readonly IRepositorioProductos _repo;

    public ManejadorConsultas(IRepositorioProductos repo) => _repo = repo;

    public List<ResumenProducto> Listar(ListarProductos consulta) =>
        _repo.Listar()
            .Where(p => p.Precio <= consulta.PrecioMaximo)
            .OrderBy(p => p.Nombre)
            .Select(p => new ResumenProducto(p.Nombre, $"{p.Precio:F2} EUR"))
            .ToList();

    public ResumenProducto? Buscar(BuscarProducto consulta)
    {
        var p = _repo.Obtener(consulta.Id);
        return p == null ? null : new ResumenProducto(p.Nombre, $"{p.Precio:F2} EUR");
    }
}

class Program
{
    static void Main()
    {
        var repo = new RepositorioMemoria();
        var comandos = new ManejadorComandos(repo);
        var consultas = new ManejadorConsultas(repo);
        comandos.Crear(new CrearProducto(1, "lapiz", 1.5));
        comandos.Crear(new CrearProducto(2, "cuaderno", 3.0));
        foreach (var r in consultas.Listar(new ListarProductos()))
            Console.WriteLine($"{r.Nombre}: {r.PrecioTexto}");
        // cuaderno: 3.00 EUR
        // lapiz: 1.50 EUR
    }
}
