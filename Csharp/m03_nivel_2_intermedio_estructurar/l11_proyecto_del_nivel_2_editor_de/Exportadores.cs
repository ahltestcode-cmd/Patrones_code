namespace EditorDocumentos;

public abstract class Exportador
{
    public string Exportar(string titulo, string texto)
    {
        var partes = new List<string> { Encabezado(titulo), Cuerpo(texto) };
        var pie = Pie();
        if (pie != "")
        {
            partes.Add(pie);
        }
        return string.Join("\n", partes);
    }

    protected abstract string Encabezado(string titulo);

    protected abstract string Cuerpo(string texto);

    protected virtual string Pie() => "";
}

public class ExportadorMarkdown : Exportador
{
    protected override string Encabezado(string titulo) => "# " + titulo;

    protected override string Cuerpo(string texto) => texto;
}

public class ExportadorHtml : Exportador
{
    protected override string Encabezado(string titulo) => "<h1>" + titulo + "</h1>";

    protected override string Cuerpo(string texto) =>
        texto == "" ? "" : string.Join("\n", texto.Split('\n').Select(l => "<p>" + l + "</p>"));

    protected override string Pie() => "<!-- fin -->";
}
