public static class Pruebas
{
    private static void Afirmar(bool condicion, string mensaje)
    {
        if (!condicion) throw new Exception($"FALLA: {mensaje}");
        Console.WriteLine($"ok: {mensaje}");
    }

    private static bool Lanza(Action accion)
    {
        try { accion(); return false; }
        catch (ErrorAgenda) { return true; }
    }

    public static void Ejecutar()
    {
        var s = new ServicioAgenda(new RepositorioMemoria());
        s.Agregar("Zoe", "z@x.com");
        s.Agregar("Ana", "a@x.com");
        Afirmar(s.Listar()[0].Nombre == "Ana", "listado ordenado por nombre");
        Afirmar(Lanza(() => s.Agregar(" ", "b@x.com")), "nombre vacío rechazado");
        Afirmar(Lanza(() => s.Agregar("Bea", "sin-arroba")), "correo sin @ rechazado");
        Afirmar(Lanza(() => s.Agregar("Otra", "A@X.COM")), "correo repetido rechazado");

        var ruta = Path.Combine(Path.GetTempPath(), $"agenda-{Guid.NewGuid()}.txt");
        try
        {
            new ServicioAgenda(new RepositorioArchivo(ruta)).Agregar("Ana", "a@x.com");
            var otro = new ServicioAgenda(new RepositorioArchivo(ruta));
            Afirmar(otro.Listar().Count == 1, "archivo persiste entre instancias");
            Afirmar(Lanza(() => otro.Agregar("Ana2", "A@x.com")), "duplicado detectado en archivo");
        }
        finally
        {
            if (File.Exists(ruta)) File.Delete(ruta);
        }
        Console.WriteLine("Todas las pruebas pasan");
    }
}
