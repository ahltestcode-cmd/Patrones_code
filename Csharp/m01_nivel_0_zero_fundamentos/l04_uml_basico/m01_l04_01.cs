using System;

public class CuentaBancaria
{
    private double saldo = 0.0; // - saldo

    public void Depositar(double monto) // + Depositar
    {
        saldo += monto;
    }

    public double ObtenerSaldo() // + ObtenerSaldo
    {
        return saldo;
    }
}

public class Programa
{
    public static void Main()
    {
        var cuenta = new CuentaBancaria();
        cuenta.Depositar(50);
        Console.WriteLine(cuenta.ObtenerSaldo()); // 50
    }
}
