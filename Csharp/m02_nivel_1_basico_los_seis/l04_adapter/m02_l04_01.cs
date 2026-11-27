using System;

public interface IPago
{
    string Pagar(decimal euros);
}

// Clase externa: NO la podemos modificar.
public class PasarelaAntigua
{
    public bool RealizarPagoEnCentimos(int centimos)
    {
        Console.WriteLine($"[Pasarela] cobrando {centimos} céntimos");
        return true;
    }
}

public static class Programa
{
    public static void Main()
    {
        // IPago pago = new PasarelaAntigua();  // ERROR de compilación:
        // PasarelaAntigua no implementa IPago.
        Console.WriteLine(new PasarelaAntigua() is IPago); // False
    }
}
