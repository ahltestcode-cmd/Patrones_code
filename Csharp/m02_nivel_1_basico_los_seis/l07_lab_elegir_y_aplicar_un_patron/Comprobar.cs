namespace Lab;

public static class Comprobar
{
    public static void Igual<T>(T esperado, T real, string nombre)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, real))
            throw new Exception($"{nombre}: esperado {esperado}, obtenido {real}");
    }

    public static void Cierto(bool condicion, string nombre)
    {
        if (!condicion) throw new Exception($"{nombre}: la condición era falsa");
    }

    public static void Lanza<TEx>(Action accion, string nombre) where TEx : Exception
    {
        try { accion(); }
        catch (TEx) { return; }
        throw new Exception($"{nombre}: no lanzó {typeof(TEx).Name}");
    }
}
