using System;

public static class Programa
{
    public static void Main(string[] args)
    {
        string modo = args.Length > 0 ? args[0] : "memoria";
        IRepositorioTareas repo = modo == "archivo"
            ? new RepositorioArchivo("tareas.json")
            : new RepositorioMemoria();
        var servicio = new ServicioTareas(repo);

        var t = servicio.Crear("Estudiar Repository");
        servicio.Crear("Probar la inyección");
        servicio.Completar(t.Id);
        foreach (var p in servicio.Pendientes())
            Console.WriteLine($"{p.Id} {p.Titulo}");
        // Salida con modo memoria: 2 Probar la inyección
    }
}
