using System;
using System.Collections.Generic;
using System.Text;

class InformeTexto
{
    public string Generar(List<string> datos)
    {
        var sb = new StringBuilder("== INFORME ==\n");
        foreach (var d in datos) sb.Append($"- {d}\n");
        sb.Append("== FIN ==");
        return sb.ToString();
    }
}

class InformeHtml
{
    public string Generar(List<string> datos)
    {
        var sb = new StringBuilder("<h1>INFORME</h1>\n<ul>\n");
        foreach (var d in datos) sb.Append($"<li>{d}</li>\n");
        sb.Append("</ul>");
        return sb.ToString();
    }
}

class Programa
{
    static void Main()
    {
        Console.WriteLine(new InformeTexto().Generar(new List<string> { "a", "b" }));
        // == INFORME ==
        // - a
        // - b
        // == FIN ==
    }
}
