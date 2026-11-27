namespace EditorDocumentos;

public class Editor
{
    private static readonly Dictionary<string, Func<INodo, INodo>> Formatos = new()
    {
        ["negrita"] = n => new Negrita(n),
        ["cursiva"] = n => new Cursiva(n),
    };

    private readonly Seccion _raiz = new("");
    private readonly Historial _historial = new();

    public Editor(string titulo)
    {
        Titulo = titulo;
    }

    public string Titulo { get; }

    public Seccion AgregarSeccion(string titulo)
    {
        var seccion = new Seccion(titulo);
        _historial.Ejecutar(new AgregarNodo(_raiz, seccion));
        return seccion;
    }

    public void AgregarParrafo(string texto, Seccion? seccion = null)
    {
        _historial.Ejecutar(new AgregarNodo(seccion ?? _raiz, new Parrafo(texto)));
    }

    public void Formatear(int indice, string formato, Seccion? seccion = null)
    {
        if (!Formatos.TryGetValue(formato, out var fabrica))
        {
            throw new ArgumentException($"Formato desconocido: {formato}");
        }
        _historial.Ejecutar(new AplicarFormato(seccion ?? _raiz, indice, fabrica));
    }

    public bool Deshacer() => _historial.Deshacer();

    public bool Rehacer() => _historial.Rehacer();

    public string Render() => _raiz.Render();

    public int ContarParrafos() => _raiz.Contar();

    public string Exportar(Exportador exportador) => exportador.Exportar(Titulo, Render());
}
