using System;

class Pedido
{
    private readonly string tipo;
    private readonly double total;
    public Pedido(string tipo, double total) { this.tipo = tipo; this.total = total; }

    public void Cobrar()
    {
        if (tipo == "tarjeta") Console.WriteLine($"Tarjeta: {total}");
        else if (tipo == "paypal") Console.WriteLine($"PayPal: {total}");
    }

    public void Guardar() => Console.WriteLine("Guardado en base de datos");
}

class Program
{
    static void Main() => new Pedido("tarjeta", 50).Cobrar(); // Tarjeta: 50
}
