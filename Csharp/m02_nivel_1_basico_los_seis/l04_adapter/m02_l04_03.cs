using System;

public interface IPago
{
    string Pagar(decimal euros);
}

public interface IPasarelaCentimos
{
    bool RealizarPagoEnCentimos(int centimos);
}

public class PasarelaAdapter : IPago
{
    private readonly IPasarelaCentimos _pasarela;

    public PasarelaAdapter(IPasarelaCentimos pasarela)
    {
        _pasarela = pasarela;
    }

    public string Pagar(decimal euros)
    {
        bool ok = _pasarela.RealizarPagoEnCentimos((int)Math.Round(euros * 100));
        return ok ? "Pago aceptado" : "Pago rechazado";
    }
}

public class PasarelaFalsa : IPasarelaCentimos
{
    private readonly bool _resultado;
    public int? Recibido { get; private set; }

    public PasarelaFalsa(bool resultado)
    {
        _resultado = resultado;
    }

    public bool RealizarPagoEnCentimos(int centimos)
    {
        Recibido = centimos;
        return _resultado;
    }
}

public static class Programa
{
    static void Comprobar(bool condicion, string mensaje)
    {
        if (!condicion) throw new Exception("Falla: " + mensaje);
    }

    public static void Main()
    {
        var falsa = new PasarelaFalsa(true);
        IPago adaptador = new PasarelaAdapter(falsa);

        Comprobar(adaptador.Pagar(0.3m) == "Pago aceptado", "aceptado");
        Comprobar(falsa.Recibido == 30, "céntimos");
        Comprobar(new PasarelaAdapter(new PasarelaFalsa(false)).Pagar(5m)
                  == "Pago rechazado", "rechazado");
        Console.WriteLine("Todas las comprobaciones pasan");
        // Todas las comprobaciones pasan
    }
}
