using System;

interface ITarifa                        // Strategy
{
    double Calcular(double pesoKg);
}

class TarifaEstandar : ITarifa           // ConcreteStrategy
{
    public double Calcular(double pesoKg) => 3.0 + 0.5 * pesoKg;
}

class TarifaExpress : ITarifa            // ConcreteStrategy
{
    public double Calcular(double pesoKg) => 8.0 + 1.0 * pesoKg;
}

class Envio                              // Context
{
    private readonly ITarifa tarifa;
    public Envio(ITarifa tarifa) { this.tarifa = tarifa; }

    public double Coste(double pesoKg) => tarifa.Calcular(pesoKg);
}

class Program
{
    static void Main()
    {
        Console.WriteLine(new Envio(new TarifaEstandar()).Coste(2)); // 4
        Console.WriteLine(new Envio(new TarifaExpress()).Coste(2));  // 10
    }
}
