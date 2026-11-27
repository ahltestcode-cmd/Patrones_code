using System;

record Ficha(string Recurso, int Etapa, bool ProblemaAntes, bool Costes, bool Codigo, string Decision);

class Program
{
    static void Main()
    {
        var ficha = new Ficha(
            "Head First Design Patterns", 1, true, true, false,
            "Leer capitulos de Strategy y Observer; traducir ejemplos");

        int puntos = (ficha.ProblemaAntes ? 1 : 0) + (ficha.Costes ? 1 : 0) + (ficha.Codigo ? 1 : 0);
        Console.WriteLine($"{ficha.Recurso} -> {puntos} de 3");
        // Salida: Head First Design Patterns -> 2 de 3
    }
}
