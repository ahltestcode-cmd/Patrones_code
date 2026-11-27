using System;

sealed class Configuracion
{
    // Lazy<T> crea el valor en el primer acceso y es seguro entre hilos
    private static readonly Lazy<Configuracion> _instancia =
        new Lazy<Configuracion>(() => new Configuracion());

    public string Idioma { get; set; } = "es";

    private Configuracion() { }   // nadie puede hacer new desde fuera

    public static Configuracion Instancia => _instancia.Value;
}

class Programa
{
    static void Main()
    {
        var a = Configuracion.Instancia;
        var b = Configuracion.Instancia;
        a.Idioma = "en";
        Console.WriteLine(b.Idioma);                // en
        Console.WriteLine(ReferenceEquals(a, b));   // True
    }
}
