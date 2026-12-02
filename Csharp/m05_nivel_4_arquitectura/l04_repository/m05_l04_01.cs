using System;
using System.Collections.Generic;

public class ServicioTareas
{
    private readonly Dictionary<int, Dictionary<string, object>> _datos = new();

    public void Crear(int id, string titulo)
    {
        if (string.IsNullOrEmpty(titulo))
            throw new ArgumentException("El título es obligatorio");
        _datos[id] = new Dictionary<string, object>
        {
            ["titulo"] = titulo,
            ["hecha"] = false
        };
    }

    public void Completar(int id) => _datos[id]["hecha"] = true;

    public object Leer(int id, string campo) => _datos[id][campo];
}

public static class Programa
{
    public static void Main()
    {
        var servicio = new ServicioTareas();
        servicio.Crear(1, "Estudiar Repository");
        servicio.Completar(1);
        Console.WriteLine(servicio.Leer(1, "hecha")); // True
    }
}
