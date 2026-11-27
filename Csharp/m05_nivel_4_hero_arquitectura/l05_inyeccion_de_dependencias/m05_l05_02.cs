using System;

interface IEmisor
{
    void Enviar(string destino, string texto);
}

class EmisorCorreo : IEmisor
{
    public void Enviar(string destino, string texto) =>
        Console.WriteLine($"Correo a {destino}: {texto}");
}

class EmisorSms : IEmisor
{
    public void Enviar(string destino, string texto) =>
        Console.WriteLine($"SMS a {destino}: {texto}");
}

class ServicioBienvenida
{
    private readonly IEmisor _emisor;

    public ServicioBienvenida(IEmisor emisor)
    {
        _emisor = emisor ?? throw new ArgumentNullException(nameof(emisor));
    }

    public void DarBienvenida(string usuario) =>
        _emisor.Enviar(usuario, $"Hola, {usuario}");
}

class Program
{
    static void Main()
    {
        new ServicioBienvenida(new EmisorCorreo()).DarBienvenida("ana");
        // Salida: Correo a ana: Hola, ana
        new ServicioBienvenida(new EmisorSms()).DarBienvenida("ana");
        // Salida: SMS a ana: Hola, ana
    }
}
