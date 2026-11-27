using System;

class CorreoSmtp
{
    public void Enviar(string texto) => Console.WriteLine($"SMTP: {texto}");
}

class Registro
{
    private readonly CorreoSmtp canal = new CorreoSmtp(); // dependencia fija
    public void Alta(string nombre) => canal.Enviar($"Bienvenido {nombre}");
}

class Program
{
    static void Main() => new Registro().Alta("Ana"); // SMTP: Bienvenido Ana
}
