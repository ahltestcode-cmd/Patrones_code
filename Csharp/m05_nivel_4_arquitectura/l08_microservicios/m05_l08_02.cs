using System;

public interface IInventario
{
    bool HayStock(string producto, int cantidad);
}

public class ErrorDeRed : Exception
{
    public ErrorDeRed(string mensaje) : base(mensaje) { }
}

public class RedSimulada
{
    public bool Caida { get; }

    public RedSimulada(bool caida = false)
    {
        Caida = caida;
    }

    public bool Peticion(string producto, int cantidad)
    {
        if (Caida) throw new ErrorDeRed("el servicio no responde");
        return producto == "lapiz" && cantidad <= 10;
    }
}

public class InventarioRemoto : IInventario
{
    private readonly RedSimulada _red;

    public InventarioRemoto(RedSimulada red)
    {
        _red = red;
    }

    public bool HayStock(string producto, int cantidad)
    {
        try
        {
            return _red.Peticion(producto, cantidad);
        }
        catch (ErrorDeRed)
        {
            return false; // decisión de negocio: ante la duda, no vender
        }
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
        Console.WriteLine(new ServicioPedidos(new InventarioRemoto(new RedSimulada())).CrearPedido("lapiz", 3));            // aceptado
        Console.WriteLine(new ServicioPedidos(new InventarioRemoto(new RedSimulada(true))).CrearPedido("lapiz", 3));        // rechazado: sin stock
    }
}
