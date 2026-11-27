using System;

class EmisorCorreo
{
    public void Enviar(string destino, string texto)
    {
        // Simula un envío real (red, servidor SMTP...)
        Console.WriteLine($"Correo real a {destino}: {texto}");
    }
}

class ServicioBienvenida
{
    private readonly EmisorCorreo _emisor = new EmisorCorreo(); // creada dentro

    public void DarBienvenida(string usuario)
    {
        _emisor.Enviar($"{usuario}@mail.com", $"Hola, {usuario}");
    }
}

class Program
{
    static void Main()
    {
        new ServicioBienvenida().DarBienvenida("ana");
        // Salida: Correo real a ana@mail.com: Hola, ana
    }
}
