using System;

class ServicioCorreo
{
    public void Enviar(string destino, string texto) =>
        Console.WriteLine($"Correo a {destino}: {texto}");
}

class Pedido
{
    private readonly string _cliente;
    private readonly ServicioCorreo _correo = new ServicioCorreo(); // clase concreta

    public Pedido(string cliente) { _cliente = cliente; }

    public void Confirmar() => _correo.Enviar(_cliente, "Pedido confirmado");
}

class Program
{
    static void Main()
    {
        new Pedido("ana@mail.com").Confirmar();
        // Salida: Correo a ana@mail.com: Pedido confirmado
    }
}
