using System;

interface ITarifa { double Calcular(double pesoKg); }

class TarifaEstandar : ITarifa
{
    public double Calcular(double pesoKg) => 3.0 + 0.5 * pesoKg;
}

class TarifaExpress : ITarifa
{
    public double Calcular(double pesoKg) => 8.0 + 1.0 * pesoKg;
}

class Envio
{
    private ITarifa tarifa;
    public Envio(ITarifa tarifa) { this.tarifa = tarifa; }

    public void CambiarTarifa(ITarifa nueva) { tarifa = nueva; }
    public double Coste(double pesoKg) => tarifa.Calcular(pesoKg);
}

class Program
{
    static void Main()
    {
        var envio = new Envio(new TarifaEstandar());
        Console.WriteLine(envio.Coste(4)); // 5
        envio.CambiarTarifa(new TarifaExpress());
        Console.WriteLine(envio.Coste(4)); // 12
    }
}
