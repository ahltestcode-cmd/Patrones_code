using System;
using System.Collections.Generic;

public interface IEvento { }

public record DineroDepositado(int Importe) : IEvento;

public record DineroRetirado(int Importe) : IEvento;

public class Cuenta
{
    private readonly List<IEvento> _pendientes = new();

    public int Saldo { get; private set; }
    public IReadOnlyList<IEvento> Pendientes => _pendientes;

    public void Aplicar(IEvento evento)
    {
        switch (evento)
        {
            case DineroDepositado e:
                Saldo += e.Importe;
                break;
            case DineroRetirado e:
                Saldo -= e.Importe;
                break;
        }
    }

    private void Registrar(IEvento evento)
    {
        Aplicar(evento);
        _pendientes.Add(evento);
    }

    public void Depositar(int importe)
    {
        if (importe <= 0)
        {
            throw new ArgumentException("El importe debe ser positivo");
        }
        Registrar(new DineroDepositado(importe));
    }

    public void Retirar(int importe)
    {
        if (importe > Saldo)
        {
            throw new InvalidOperationException("Saldo insuficiente");
        }
        Registrar(new DineroRetirado(importe));
    }
}

public static class Programa
{
    public static void Main()
    {
        var cuenta = new Cuenta();
        cuenta.Depositar(100);
        cuenta.Retirar(30);
        try
        {
            cuenta.Retirar(500);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e.Message); // Saldo insuficiente
        }
        Console.WriteLine(cuenta.Saldo); // 70
        Console.WriteLine(cuenta.Pendientes.Count); // 2
    }
}
