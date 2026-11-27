using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class Pruebas
{
    public static void ProbarServicio()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        var t = servicio.Crear("  Escribir  ");
        if (t.Titulo != "Escribir") throw new Exception("Título sin recortar");
        servicio.Completar(t.Id);
        if (servicio.Pendientes().Count != 0) throw new Exception("Debía estar completada");

        try { servicio.Crear("   "); throw new Exception("Debía fallar"); }
        catch (ArgumentException) { }

        try { servicio.Completar(99); throw new Exception("Debía fallar"); }
        catch (KeyNotFoundException) { }

        Console.WriteLine("Servicio OK");
    }
}
