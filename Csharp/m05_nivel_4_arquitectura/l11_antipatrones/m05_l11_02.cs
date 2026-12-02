using System;
using System.Collections.Generic;
using System.Linq;

public class Pedido
{
    public List<(string Nombre, double Precio)> Lineas { get; } = new();
    public void Agregar(string nombre, double precio) => Lineas.Add((nombre, precio));
    public double Total() => Lineas.Sum(l => l.Precio);
}

public class FormateadorRecibo
{
    public string Formatear(Pedido pedido)
    {
        var texto = string.Join("\n", pedido.Lineas.Select(l => $"{l.Nombre}: {l.Precio:F2}"));
        return texto + $"\nTOTAL: {pedido.Total():F2}";
    }
}

public class ServicioPedidos
{
    private readonly FormateadorRecibo _formateador;
    private readonly Action<string, string> _notificador;

    public ServicioPedidos(FormateadorRecibo formateador, Action<string, string> notificador)
    {
        _formateador = formateador;
        _notificador = notificador;
    }

    public string Cerrar(Pedido pedido, string correo)
    {
        var recibo = _formateador.Formatear(pedido);
        _notificador(correo, recibo);
        return recibo;
    }
}

public static class Programa
{
    public static void Main()
    {
        var enviados = new List<string>();
        var servicio = new ServicioPedidos(new FormateadorRecibo(), (c, r) => enviados.Add(c));
        var p = new Pedido();
        p.Agregar("Libro", 12.5);
        servicio.Cerrar(p, "ana@correo.com");
        Console.WriteLine(string.Join(",", enviados)); // ana@correo.com
    }
}
