using System;

interface ICanal { void Enviar(string texto); }

class CorreoSmtp : ICanal
{
    public void Enviar(string texto) => Console.WriteLine($"SMTP: {texto}");
}

class Sms : ICanal
{
    public void Enviar(string texto) => Console.WriteLine($"SMS: {texto}");
}

class Registro
{
    private readonly ICanal canal;
    public Registro(ICanal canal) { this.canal = canal; } // se entrega desde fuera
    public void Alta(string nombre) => canal.Enviar($"Bienvenido {nombre}");
}

class Program
{
    static void Main()
    {
        new Registro(new CorreoSmtp()).Alta("Ana"); // SMTP: Bienvenido Ana
        new Registro(new Sms()).Alta("Ana");        // SMS: Bienvenido Ana
    }
}
