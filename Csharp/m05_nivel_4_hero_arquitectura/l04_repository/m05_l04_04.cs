using System;
using System.Collections.Generic;
using System.Linq;

public static class Pruebas
{
    public static void Main()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        servicio.Crear(1, "A");
        servicio.Completar(1);
        if (servicio.Pendientes().Any()) throw new Exception("Debía estar vacío");

        try { servicio.Crear(2, ""); throw new Exception("Debía fallar"); }
        catch (ArgumentException) { }

        try { servicio.Completar(99); throw new Exception("Debía fallar"); }
        catch (KeyNotFoundException) { }

        Console.WriteLine("OK"); // OK
    }
}
