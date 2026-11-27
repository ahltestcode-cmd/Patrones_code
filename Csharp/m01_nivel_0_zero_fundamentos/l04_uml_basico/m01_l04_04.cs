using System;
using System.Collections.Generic;

public class Habitacion
{
    public string Nombre { get; }
    public Habitacion(string nombre) { Nombre = nombre; }
}

public class Casa
{
    // composición: la casa CREA sus habitaciones
    public List<Habitacion> Habitaciones { get; } = new List<Habitacion>
    {
        new Habitacion("Salón"),
        new Habitacion("Cocina")
    };
}

public class Programa
{
    public static void Main()
    {
        var casa = new Casa();
        foreach (var h in casa.Habitaciones)
            Console.WriteLine(h.Nombre); // Salón, luego Cocina
    }
}
