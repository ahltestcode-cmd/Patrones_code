using System;
using System.Collections.Generic;

public interface IEvento { }

public record CuentaAbierta(string Titular) : IEvento;

public record DineroDepositado(int Importe) : IEvento;

public record DineroRetirado(int Importe) : IEvento;

public class Cuenta
{
    public string Titular { get; private set; } = "";
    public int Saldo { get; private set; }

    public void Aplicar(IEvento evento)
    {
        switch (evento)
        {
            case CuentaAbierta e:
                Titular = e.Titular;
                break;
            case DineroDepositado e:
                Saldo += e.Importe;
                break;
            case DineroRetirado e:
                Saldo -= e.Importe;
                break;
        }
    }

    public static Cuenta Reconstruir(IEnumerable<IEvento> eventos)
    {
        var cuenta = new Cuenta();
        foreach (var evento in eventos)
        {
            cuenta.Aplicar(evento);
        }
        return cuenta;
    }
}

public static class Programa
{
    public static void Main()
    {
        var historial = new List<IEvento>
        {
            new CuentaAbierta("Ana"),
            new DineroDepositado(100),
            new DineroRetirado(30)
        };
        var cuenta = Cuenta.Reconstruir(historial);
        Console.WriteLine($"{cuenta.Titular} {cuenta.Saldo}"); // Ana 70
    }
}
