using System;
using System.Diagnostics;

class BebidaFalsa : IBebida
{
    public string Descripcion() => "X";
    public double Precio() => 10.0;
}

class Pruebas
{
    static void Main()
    {
        // Reutiliza IBebida y Leche de la sección anterior
        Debug.Assert(new Leche(new BebidaFalsa()).Precio() == 10.5);
        Debug.Assert(new Leche(new BebidaFalsa()).Descripcion() == "X, leche");
        Console.WriteLine("OK"); // OK
    }
}
