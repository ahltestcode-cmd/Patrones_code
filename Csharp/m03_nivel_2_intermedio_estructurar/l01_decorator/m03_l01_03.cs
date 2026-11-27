using System;

interface IEnviador
{
    string Enviar(string mensaje);
}

class EnviadorBasico : IEnviador
{
    public string Enviar(string mensaje) => $"enviado: {mensaje}";
}

class EnviadorConLog : IEnviador
{
    private readonly IEnviador _interno;
    public EnviadorConLog(IEnviador interno) { _interno = interno; }

    public string Enviar(string mensaje)
    {
        Console.WriteLine($"[log] enviando '{mensaje}'");
        string resultado = _interno.Enviar(mensaje);
        Console.WriteLine($"[log] resultado: {resultado}");
        return resultado;
    }
}

class EnviadorMayusculas : IEnviador
{
    private readonly IEnviador _interno;
    public EnviadorMayusculas(IEnviador interno) { _interno = interno; }
    public string Enviar(string mensaje) => _interno.Enviar(mensaje.ToUpper());
}

class Program
{
    static void Main()
    {
        IEnviador enviador = new EnviadorConLog(new EnviadorMayusculas(new EnviadorBasico()));
        enviador.Enviar("hola");
        // [log] enviando 'hola'
        // [log] resultado: enviado: HOLA
    }
}
