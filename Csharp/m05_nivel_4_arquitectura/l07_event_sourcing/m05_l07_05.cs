using System;
using System.Collections.Generic;

public interface IEvento { }

public record DineroDepositado(int Importe) : IEvento;

public record DineroRetirado(int Importe) : IEvento;

public record Resumen(int Depositado, int Movimientos);

public static class Programa
{
    public static Resumen ProyectarResumen(IEnumerable<IEvento> eventos)
    {
        int depositado = 0;
        int movimientos = 0;
        foreach (var evento in eventos)
        {
            movimientos++;
            if (evento is DineroDepositado d)
            {
                depositado += d.Importe;
            }
        }
        return new Resumen(depositado, movimientos);
    }

    public static void Main()
    {
        var historial = new List<IEvento>
        {
            new DineroDepositado(100),
            new DineroRetirado(30),
            new DineroDepositado(50)
        };
        Console.WriteLine(ProyectarResumen(historial)); // Resumen { Depositado = 150, Movimientos = 3 }
    }
}
