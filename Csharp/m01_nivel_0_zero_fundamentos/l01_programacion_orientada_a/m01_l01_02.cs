using System;

var c = new Cuenta(100);
c.Retirar(30);
Console.WriteLine(c.Saldo);  // 70
try
{
    c.Retirar(500);
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);  // Saldo insuficiente
}

class Cuenta
{
    public decimal Saldo { get; private set; }

    public Cuenta(decimal saldo) { Saldo = saldo; }

    public void Retirar(decimal cantidad)
    {
        if (cantidad > Saldo)
            throw new InvalidOperationException("Saldo insuficiente");
        Saldo -= cantidad;
    }
}
