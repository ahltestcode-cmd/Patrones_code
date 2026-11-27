using System;
using System.Collections.Generic;

abstract class Informe
{
    public string Generar(List<string> datos)
    {
        var partes = new List<string> { Cabecera() };
        var extra = Nota();                 // hook
        if (extra != null) partes.Add(extra);
        foreach (var d in datos) partes.Add(Fila(d));
        partes.Add(Pie());
        return string.Join("\n", partes);
    }

    protected virtual string Nota() => null;   // hook: por defecto no hace nada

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

class InformeConNota : InformeTexto
{
    protected override string Nota() => "(datos provisionales)";
}

class Programa
{
    static void Main()
    {
        Console.WriteLine(new InformeTexto().Generar(new List<string> { "a" }));
        // == INFORME ==
        // - a
        // == FIN ==
        Console.WriteLine(new InformeConNota().Generar(new List<string> { "a" }));
        // == INFORME ==
        // (datos provisionales)
        // - a
        // == FIN ==
    }
}
