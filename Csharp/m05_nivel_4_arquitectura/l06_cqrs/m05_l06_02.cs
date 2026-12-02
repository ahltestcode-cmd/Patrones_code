using System;
using System.Collections.Generic;
using System.Linq;

class Producto
{
    public int Id { get; }
    public string Nombre { get; }
    public double Precio { get; set; }

    public Producto(int id, string nombre, double precio)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
    }
}

interface IRepositorioProductos
{
    void Agregar(Producto producto);
    Producto? Obtener(int id);
    IReadOnlyList<Producto> Listar();
}

class RepositorioMemoria : IRepositorioProductos
{
    private readonly Dictionary<int, Producto> _datos = new();

    public void Agregar(Producto producto) => _datos[producto.Id] = producto;

    public Producto? Obtener(int id) => _datos.GetValueOrDefault(id);

    public IReadOnlyList<Producto> Listar() => _datos.Values.ToList();
}

record CrearProducto(int Id, string Nombre, double Precio);

record CambiarPrecio(int Id, double NuevoPrecio);

class ManejadorComandos
{
    private readonly IRepositorioProductos _repo;

    public ManejadorComandos(IRepositorioProductos repo) => _repo = repo;

    public void Crear(CrearProducto cmd)
    {
        if (cmd.Precio <= 0) throw new ArgumentException("El precio debe ser positivo");
        if (_repo.Obtener(cmd.Id) != null) throw new ArgumentException("El producto ya existe");
        _repo.Agregar(new Producto(cmd.Id, cmd.Nombre, cmd.Precio));
    }

    public void CambiarPrecio(CambiarPrecio cmd)
    {
        if (cmd.NuevoPrecio <= 0) throw new ArgumentException("El precio debe ser positivo");
        var producto = _repo.Obtener(cmd.Id)
            ?? throw new ArgumentException("Producto inexistente");
        producto.Precio = cmd.NuevoPrecio;
        _repo.Agregar(producto);
    }
}

class Program
{
    static void Main()
    {
        var repo = new RepositorioMemoria();
        var manejador = new ManejadorComandos(repo);
        manejador.Crear(new CrearProducto(1, "lapiz", 1.5));
        manejador.CambiarPrecio(new CambiarPrecio(1, 2.0));
        Console.WriteLine(repo.Obtener(1)!.Precio); // 2
    }
}
