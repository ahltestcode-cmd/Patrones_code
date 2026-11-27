using System;
using System.Collections.Generic;

public interface IEvento { }

public record DineroDepositado(int Importe) : IEvento;

public record DineroRetirado(int Importe) : IEvento;

public class AlmacenEventos
{
    private readonly Dictionary<string, List<IEvento>> _flujos = new();

    public void Agregar(string idCuenta, IEnumerable<IEvento> eventos)
    {
        if (!_flujos.ContainsKey(idCuenta))
        {
            _flujos[idCuenta] = new List<IEvento>();
        }
        _flujos[idCuenta].AddRange(eventos);
    }

    public List<IEvento> Leer(string idCuenta)
    {
        return _flujos.TryGetValue(idCuenta, out var lista)
            ? new List<IEvento>(lista)
            : new List<IEvento>();
    }
}

public class Cuenta
{
    public int Saldo { get; private set; }
    public List<IEvento> Pendientes { get; } = new();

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

    public void Depositar(int importe)
    {
        var evento = new DineroDepositado(importe);
        Aplicar(evento);
        Pendientes.Add(evento);
    }

    public void Retirar(int importe)
    {
        if (importe > Saldo)
        {
            throw new InvalidOperationException("Saldo insuficiente");
        }
        var evento = new DineroRetirado(importe);
        Aplicar(evento);
        Pendientes.Add(evento);
    }
}

public class ServicioCuentas
{
    private readonly AlmacenEventos _almacen;

    public ServicioCuentas(AlmacenEventos almacen)
    {
        _almacen = almacen;
    }

    private Cuenta Cargar(string idCuenta)
    {
        var cuenta = new Cuenta();
        foreach (var evento in _almacen.Leer(idCuenta))
        {
            cuenta.Aplicar(evento);
        }
        return cuenta;
    }

    public void Depositar(string idCuenta, int importe)
    {
        var cuenta = Cargar(idCuenta);
        cuenta.Depositar(importe);
        _almacen.Agregar(idCuenta, cuenta.Pendientes);
    }

    public void Retirar(string idCuenta, int importe)
    {
        var cuenta = Cargar(idCuenta);
        cuenta.Retirar(importe);
        _almacen.Agregar(idCuenta, cuenta.Pendientes);
    }

    public int Saldo(string idCuenta)
    {
        return Cargar(idCuenta).Saldo;
    }
}

public static class Programa
{
    public static void Main()
    {
        var servicio = new ServicioCuentas(new AlmacenEventos());
        servicio.Depositar("A1", 100);
        servicio.Retirar("A1", 30);
        Console.WriteLine(servicio.Saldo("A1")); // 70
        Console.WriteLine(servicio.Saldo("B2")); // 0
    }
}
