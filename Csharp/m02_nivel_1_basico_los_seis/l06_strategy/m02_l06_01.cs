using System;

class Envio
{
    private readonly string tipo;
    public Envio(string tipo) { this.tipo = tipo; }

    public double Coste(double pesoKg)
    {
        if (tipo == "estandar") return 3.0 + 0.5 * pesoKg;
        else if (tipo == "express") return 8.0 + 1.0 * pesoKg;
        else throw new ArgumentException("tipo desconocido");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine(new Envio("estandar").Coste(2)); // 4
        Console.WriteLine(new Envio("express").Coste(2));  // 10
    }
}
