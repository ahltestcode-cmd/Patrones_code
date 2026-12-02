using System;
using System.Collections.Generic;

public interface IInventario
{
    bool HayStock(string producto, int cantidad);
}

public class InventarioCaido : IInventario
{
    public bool HayStock(string producto, int cantidad) => false;
}

public class InventarioEspia : IInventario
{
    public List<(string, int)> Consultas { get; } = new List<(string, int)>();

    public bool HayStock(string producto, int cantidad)
    {
        Consultas.Add((producto, cantidad));
        return true;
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
        var espia = new InventarioEspia();
        if (new ServicioPedidos(espia).CrearPedido("lapiz", 2) != "aceptado") throw new Exception("fallo 1");
        if (espia.Consultas.Count != 1 || espia.Consultas[0] != ("lapiz", 2)) throw new Exception("fallo 2");
        if (new ServicioPedidos(new InventarioCaido()).CrearPedido("lapiz", 2) != "rechazado: sin stock") throw new Exception("fallo 3");
        Console.WriteLine("pruebas OK"); // pruebas OK
    }
}
