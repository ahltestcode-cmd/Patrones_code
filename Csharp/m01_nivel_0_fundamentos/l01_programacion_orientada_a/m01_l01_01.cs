using System;

Cuenta c = new Cuenta("Ana", 100);
Console.WriteLine(c.Describir());  // Ana: 100 EUR

class Cuenta
{
    public string Titular;
    public decimal Saldo;

    public Cuenta(string titular, decimal saldo)
    {
        Titular = titular;
        Saldo = saldo;
    }

    public string Describir() => $"{Titular}: {Saldo} EUR";
}
