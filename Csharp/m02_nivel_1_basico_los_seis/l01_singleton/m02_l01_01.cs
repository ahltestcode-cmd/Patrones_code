using System;

class Configuracion
{
    public string Idioma = "es";
}

class Programa
{
    static void Main()
    {
        var a = new Configuracion();
        var b = new Configuracion();
        a.Idioma = "en";
        Console.WriteLine(b.Idioma);                   // es
        Console.WriteLine(ReferenceEquals(a, b));      // False
    }
}
