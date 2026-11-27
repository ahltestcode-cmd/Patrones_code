using System;

class Ave { }

class AveVoladora : Ave
{
    public virtual string Volar() => "vuelo";
}

class Gorrion : AveVoladora { }

class Pinguino : Ave
{
    public string Nadar() => "nado";
}

class Program
{
    static string Despegar(AveVoladora a) => a.Volar(); // un Pinguino ni compila aquí
    static void Main() => Console.WriteLine(Despegar(new Gorrion())); // vuelo
}
