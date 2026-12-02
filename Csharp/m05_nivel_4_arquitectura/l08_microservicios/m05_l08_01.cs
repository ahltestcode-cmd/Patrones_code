using System;
using System.Collections.Generic;

public interface IInventario
{
    bool HayStock(string producto, int cantidad);
}

public class InventarioLocal : IInventario
{
    private readonly Dictionary<string, int> _stock;

    public InventarioLocal(Dictionary<string, int> stock)
    {
        _stock = new Dictionary<string, int>(stock);
    }

    public bool HayStock(string producto, int cantidad)
    {
        return _stock.TryGetValue(producto, out var actual) && actual >= cantidad;
    }
}

public class ServicioPedidos
{
    private readonly IInventario _inventario;

    public ServicioPedidos(IInventario inventario)
    {
        _inventario = inventario;
    }

    public string CrearPedido(string producto, int cantidad)
    {
        if (!_inventario.HayStock(producto, cantidad))
            return "rechazado: sin stock";
        return "aceptado";
    }
}

public class Programa
{
    public static void Main()
    {
        var servicio = new ServicioPedidos(new InventarioLocal(new Dictionary<string, int> { { "lapiz", 10 } }));
        Console.WriteLine(servicio.CrearPedido("lapiz", 3));   // aceptado
        Console.WriteLine(servicio.CrearPedido("lapiz", 50));  // rechazado: sin stock
    }
}
