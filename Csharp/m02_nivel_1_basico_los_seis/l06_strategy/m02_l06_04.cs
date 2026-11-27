using System;
using System.Diagnostics;

interface ITarifa { double Calcular(double pesoKg); }

class TarifaEstandar : ITarifa
{
    public double Calcular(double pesoKg) => 3.0 + 0.5 * pesoKg;
}

class TarifaFalsa : ITarifa
{
    public double Calcular(double pesoKg) => 99.0;
}

class Envio
{
    private readonly ITarifa tarifa;
    public Envio(ITarifa tarifa) { this.tarifa = tarifa; }
    public double Coste(double pesoKg) => tarifa.Calcular(pesoKg);
}

class Program
{
    static void Main()
    {
        if (new TarifaEstandar().Calcular(2) != 4.0)
            throw new Exception("Fallo en TarifaEstandar");
        if (new Envio(new TarifaFalsa()).Coste(1000) != 99.0)
            throw new Exception("El contexto no delega");
        Console.WriteLine("OK"); // OK
    }
}
