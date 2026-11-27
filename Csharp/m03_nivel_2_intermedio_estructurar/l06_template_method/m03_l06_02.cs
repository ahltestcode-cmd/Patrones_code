using System;
using System.Collections.Generic;

abstract class Informe
{
    public string Generar(List<string> datos)   // método plantilla
    {
        var partes = new List<string> { Cabecera() };
        foreach (var d in datos) partes.Add(Fila(d));
        partes.Add(Pie());
        return string.Join("\n", partes);
    }

    protected abstract string Cabecera();
    protected abstract string Fila(string dato);
    protected abstract string Pie();
}

class InformeTexto : Informe
{
    protected override string Cabecera() => "== INFORME ==";
    protected override string Fila(string dato) => $"- {dato}";
    protected override string Pie() => "== FIN ==";
}

class InformeHtml : Informe
{
    protected override string Cabecera() => "<h1>INFORME</h1>\n<ul>";
    protected override string Fila(string dato) => $"<li>{dato}</li>";
    protected override string Pie() => "</ul>";
}

class Programa
{
    static void Main()
    {
        Informe i = new InformeTexto();
        Console.WriteLine(i.Generar(new List<string> { "a", "b" }));
        // == INFORME ==
        // - a
        // - b
        // == FIN ==
    }
}
