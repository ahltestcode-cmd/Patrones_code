using System;
using System.Collections.Generic;

class ServicioPrecios
{
    public int Llamadas { get; private set; }

    public double Precio(string producto)
    {
        Llamadas++; // simula una consulta lenta
        var datos = new Dictionary<string, double> { ["pan"] = 1.2, ["leche"] = 0.9 };
        return datos[producto];
    }
}

class Program
{
    static void Main()
    {
        var servicio = new ServicioPrecios();
        servicio.Precio("pan");
        servicio.Precio("pan");
        servicio.Precio("pan");
        Console.WriteLine(servicio.Llamadas); // 3
    }
}
