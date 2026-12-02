using System;

interface INotificador
{
    void Enviar(string destino, string texto);
}

class Correo : INotificador
{
    public void Enviar(string destino, string texto) =>
        Console.WriteLine($"Correo a {destino}: {texto}");
}

class Sms : INotificador
{
    public void Enviar(string destino, string texto) =>
        Console.WriteLine($"SMS a {destino}: {texto}");
}

class Pedido
{
    private readonly string _cliente;
    private readonly INotificador _notificador;

    public Pedido(string cliente, INotificador notificador)
    {
        _cliente = cliente;
        _notificador = notificador;
    }

    public void Confirmar() => _notificador.Enviar(_cliente, "Pedido confirmado");
}

class Program
{
    static void Main()
    {
        new Pedido("ana@mail.com", new Correo()).Confirmar(); // Correo a ana@mail.com: ...
        new Pedido("600123456", new Sms()).Confirmar();       // SMS a 600123456: ...
    }
}
