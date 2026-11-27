using System;

public interface IPago
{
    string Pagar(decimal euros);
}

public class PasarelaAntigua
{
    public bool RealizarPagoEnCentimos(int centimos)
    {
        Console.WriteLine($"[Pasarela] cobrando {centimos} céntimos");
        return true;
    }
}

public class PasarelaAdapter : IPago
{
    private readonly PasarelaAntigua _pasarela;

    public PasarelaAdapter(PasarelaAntigua pasarela)
    {
        _pasarela = pasarela;
    }

    public string Pagar(decimal euros)
    {
        int centimos = (int)Math.Round(euros * 100); // convierte el parámetro
        bool ok = _pasarela.RealizarPagoEnCentimos(centimos);
        return ok ? "Pago aceptado" : "Pago rechazado"; // convierte el resultado
    }
}

public static class Programa
{
    static void FinalizarCompra(IPago pago, decimal total)
    {
        // El cliente solo conoce el contrato IPago.
        Console.WriteLine(pago.Pagar(total));
    }

    public static void Main()
    {
        FinalizarCompra(new PasarelaAdapter(new PasarelaAntigua()), 12.5m);
        // Salida:
        // [Pasarela] cobrando 1250 céntimos
        // Pago aceptado
    }
}
