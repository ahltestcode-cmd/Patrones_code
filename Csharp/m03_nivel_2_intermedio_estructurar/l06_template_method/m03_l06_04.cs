using System;
using System.Collections.Generic;
using System.Diagnostics;

abstract class Informe
{
    public string Generar(List<string> datos)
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

class InformeEspia : Informe
{
    public List<string> Llamadas { get; } = new List<string>();
    protected override string Cabecera() { Llamadas.Add("cabecera"); return "C"; }
    protected override string Fila(string d) { Llamadas.Add($"fila:{d}"); return "F"; }
    protected override string Pie() { Llamadas.Add("pie"); return "P"; }
}

class Programa
{
    static void Main()
    {
        var espia = new InformeEspia();
        espia.Generar(new List<string> { "x", "y" });
        string orden = string.Join(",", espia.Llamadas);
        Debug.Assert(orden == "cabecera,fila:x,fila:y,pie");
        Console.WriteLine("Orden correcto: " + orden);
        // Orden correcto: cabecera,fila:x,fila:y,pie
    }
}
