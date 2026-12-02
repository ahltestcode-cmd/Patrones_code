using System;
using System.Collections.Generic;
using System.Linq;

public class Cliente
{
    public string Nombre { get; }
    public Cliente(string nombre) { Nombre = nombre; }
}

public class Linea
{
    public double Precio { get; }
    public Linea(double precio) { Precio = precio; }
}

public class Descuento
{
    public virtual double Aplicar(double total) => total;
}

public class DescuentoVip : Descuento // herencia
{
    public override double Aplicar(double total) => total * 0.9;
}

public class Pedido
{
    private readonly Cliente cliente; // asociación (llega de fuera)
    private readonly List<Linea> lineas = new List<Linea>();

    public Pedido(Cliente cliente) { this.cliente = cliente; }

    public void Anadir(double precio) =>
        lineas.Add(new Linea(precio)); // composición (se crea dentro)

    public double Total(Descuento descuento) => // dependencia (parámetro)
        descuento.Aplicar(lineas.Sum(l => l.Precio));
}

public class Programa
{
    public static void Main()
    {
        var p = new Pedido(new Cliente("Ana"));
        p.Anadir(60);
        p.Anadir(40);
        Console.WriteLine(p.Total(new DescuentoVip())); // 90
    }
}
