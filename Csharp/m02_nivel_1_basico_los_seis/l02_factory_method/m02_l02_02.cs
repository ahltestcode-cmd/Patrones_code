using System;

// Product
interface ICanal { string Enviar(string mensaje); }

// ConcreteProducts
class Email : ICanal { public string Enviar(string m) => $"Email: {m}"; }
class Sms   : ICanal { public string Enviar(string m) => $"SMS: {m}"; }

// Creator
abstract class Aviso
{
    protected abstract ICanal CrearCanal(); // método fábrica

    public string Notificar(string mensaje)
    {
        ICanal canal = CrearCanal();
        return canal.Enviar(mensaje);
    }
}

// ConcreteCreators
class AvisoEmail : Aviso { protected override ICanal CrearCanal() => new Email(); }
class AvisoSms   : Aviso { protected override ICanal CrearCanal() => new Sms(); }

class Program
{
    static void Main()
    {
        foreach (Aviso aviso in new Aviso[] { new AvisoEmail(), new AvisoSms() })
            Console.WriteLine(aviso.Notificar("Hola"));
        // Email: Hola
        // SMS: Hola
    }
}
