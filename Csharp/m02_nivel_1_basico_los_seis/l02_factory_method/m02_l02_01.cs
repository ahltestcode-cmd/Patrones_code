using System;

class Email { public string Enviar(string m) => $"Email: {m}"; }
class Sms   { public string Enviar(string m) => $"SMS: {m}"; }

class Program
{
    static string Avisar(string canal, string mensaje)
    {
        if (canal == "email") return new Email().Enviar(mensaje);
        if (canal == "sms") return new Sms().Enviar(mensaje);
        throw new ArgumentException("canal desconocido");
    }

    static void Main()
    {
        Console.WriteLine(Avisar("sms", "Hola")); // SMS: Hola
    }
}
