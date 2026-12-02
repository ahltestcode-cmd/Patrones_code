namespace Pedidos;

public static class Comprobador
{
    public static int Fallos { get; private set; }

    public static void Comprobar(string nombre, bool ok)
    {
        Console.WriteLine((ok ? "OK    " : "FALLA ") + nombre);
        if (!ok) Fallos++;
    }

    public static bool Lanza(Action accion)
    {
        try { accion(); return false; }
        catch (ArgumentException) { return true; }
    }

    public static string Temporal() => Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
}
