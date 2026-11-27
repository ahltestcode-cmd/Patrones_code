using System;

public interface IEvento { }

public record CuentaAbierta(string Titular) : IEvento;

public record DineroDepositado(int Importe) : IEvento;

public record DineroRetirado(int Importe) : IEvento;

public static class Programa
{
    public static void Main()
    {
        var evento = new DineroDepositado(100);
        Console.WriteLine(evento); // DineroDepositado { Importe = 100 }
        // evento.Importe = 5;  // no compila: los records posicionales son init-only
    }
}
