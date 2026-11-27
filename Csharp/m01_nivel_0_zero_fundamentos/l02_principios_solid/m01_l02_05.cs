using System;

class Ave
{
    public virtual string Volar() => "vuelo";
}

class Pinguino : Ave
{
    public override string Volar() =>
        throw new NotSupportedException("no vuelo"); // rompe el contrato
}

class Program
{
    static string Despegar(Ave a) => a.Volar();
    static void Main() => Console.WriteLine(Despegar(new Ave())); // vuelo
    // Despegar(new Pinguino()) lanzaría NotSupportedException
}
