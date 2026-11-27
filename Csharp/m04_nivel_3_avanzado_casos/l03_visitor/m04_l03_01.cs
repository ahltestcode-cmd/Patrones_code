using System;

public class Archivo
{
    public string Nombre { get; }
    public int Tamano { get; }

    public Archivo(string nombre, int tamano)
    {
        Nombre = nombre;
        Tamano = tamano;
    }

    public int CalcularTamano() => Tamano;

    public string Listar() => Nombre;

    // mañana: ExportarJson, Comprimir, Auditar...
}

public static class Programa
{
    public static void Main()
    {
        Console.WriteLine(new Archivo("a.txt", 10).Listar()); // a.txt
    }
}
