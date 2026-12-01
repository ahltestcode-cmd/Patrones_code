using EditorDocumentos;
using Xunit;

namespace EditorDocumentos.Tests;

public class EspiaPie : Exportador
{
    private readonly string _pie;

    public EspiaPie(string pie)
    {
        _pie = pie;
    }

    public List<string> Llamadas { get; } = new();

    protected override string Encabezado(string titulo)
    {
        Llamadas.Add("encabezado");
        return titulo;
    }

    protected override string Cuerpo(string texto)
    {
        Llamadas.Add("cuerpo");
        return texto;
    }

    protected override string Pie()
    {
        Llamadas.Add("pie");
        return _pie;
    }
}

public class EditorTests
{
    [Fact]
    public void ArbolAnidadoCuentaYMuestraTodosLosParrafos()
    {
        var raiz = new Seccion("");
        var a = new Seccion("A");
        var b = new Seccion("B");
        a.Agregar(new Parrafo("x"));
        b.Agregar(new Parrafo("y"));
        b.Agregar(new Parrafo("z"));
        a.Agregar(b);
        raiz.Agregar(a);

        Assert.Equal(3, raiz.Contar());
        Assert.Equal("## A\nx\n## B\ny\nz", raiz.Render());
    }

    [Fact]
    public void SeccionSinTituloNoEscribeLineaDeTitulo()
    {
        Assert.Equal("", new Seccion("").Render());
        Assert.Equal(0, new Seccion("").Contar());
        Assert.Equal("## T", new Seccion("T").Render());
    }

    [Fact]
    public void QuitarYReemplazarModificanLosHijos()
    {
        var uno = new Parrafo("uno");
        var seccion = new Seccion("");
        seccion.Agregar(uno);
        seccion.Agregar(new Parrafo("dos"));

        seccion.Quitar(uno);
        Assert.Equal("dos", seccion.Render());

        seccion.Reemplazar(0, new Parrafo("nuevo"));
        Assert.Equal("nuevo", seccion.Render());
        Assert.Equal(1, seccion.Contar());
    }

    [Fact]
    public void LosFormatosDelegaContar()
    {
        INodo nodo = new Negrita(new Cursiva(new Parrafo("a")));
        Assert.Equal(1, nodo.Contar());
    }

    [Fact]
    public void ElOrdenDeLosDecoradoresCambiaElResultado()
    {
        Assert.Equal("_**Hola**_", new Cursiva(new Negrita(new Parrafo("Hola"))).Render());
        Assert.Equal("**_Hola_**", new Negrita(new Cursiva(new Parrafo("Hola"))).Render());
    }

    [Fact]
    public void EditorApilaFormatosEnOrden()
    {
        var uno = new Editor("T");
        uno.AgregarParrafo("Hola");
        uno.Formatear(0, "negrita");
        uno.Formatear(0, "cursiva");
        Assert.Equal("_**Hola**_", uno.Render());

        var otro = new Editor("T");
        otro.AgregarParrafo("Hola");
        otro.Formatear(0, "cursiva");
        otro.Formatear(0, "negrita");
        Assert.Equal("**_Hola_**", otro.Render());
        Assert.Equal(1, otro.ContarParrafos());
    }

    [Fact]
    public void DeshacerYRehacerAgregarParrafos()
    {
        var editor = new Editor("T");
        editor.AgregarParrafo("a");
        editor.AgregarParrafo("b");

        Assert.True(editor.Deshacer());
        Assert.Equal("a", editor.Render());
        Assert.True(editor.Rehacer());
        Assert.Equal("a\nb", editor.Render());
        Assert.Equal(2, editor.ContarParrafos());
    }

    [Fact]
    public void DeshacerSeccionYParrafoEnOrdenInverso()
    {
        var editor = new Editor("T");
        var seccion = editor.AgregarSeccion("A");
        editor.AgregarParrafo("uno", seccion);
        Assert.Equal(1, editor.ContarParrafos());
        Assert.Equal("## A\nuno", editor.Render());

        Assert.True(editor.Deshacer());
        Assert.Equal("## A", editor.Render());
        Assert.Equal(0, editor.ContarParrafos());

        Assert.True(editor.Deshacer());
        Assert.Equal("", editor.Render());
        Assert.False(editor.Deshacer());
    }

    [Fact]
    public void DeshacerYRehacerFormato()
    {
        var editor = new Editor("T");
        editor.AgregarParrafo("Hola");
        editor.Formatear(0, "negrita");
        Assert.Equal("**Hola**", editor.Render());

        Assert.True(editor.Deshacer());
        Assert.Equal("Hola", editor.Render());
        Assert.True(editor.Rehacer());
        Assert.Equal("**Hola**", editor.Render());
    }

    [Fact]
    public void UnaAccionNuevaVaciaRehacer()
    {
        var editor = new Editor("T");
        editor.AgregarParrafo("a");
        editor.Deshacer();
        editor.AgregarParrafo("b");

        Assert.False(editor.Rehacer());
        Assert.Equal("b", editor.Render());
    }

    [Fact]
    public void DeshacerYRehacerSinHistorialDevuelvenFalso()
    {
        var editor = new Editor("T");
        Assert.False(editor.Deshacer());
        Assert.False(editor.Rehacer());
    }

    [Fact]
    public void FormatoDesconocidoLanzaErrorYNoEnsuciaElHistorial()
    {
        var editor = new Editor("T");
        editor.AgregarParrafo("Hola");

        Assert.Throws<ArgumentException>(() => editor.Formatear(0, "subrayado"));
        Assert.Equal("Hola", editor.Render());

        // Lo último que se deshace sigue siendo el párrafo, no el formato fallido.
        Assert.True(editor.Deshacer());
        Assert.Equal("", editor.Render());
    }

    [Fact]
    public void FormatearUnParrafoDentroDeUnaSeccion()
    {
        var editor = new Editor("T");
        var seccion = editor.AgregarSeccion("A");
        editor.AgregarParrafo("uno", seccion);
        editor.AgregarParrafo("dos", seccion);
        editor.Formatear(1, "cursiva", seccion);

        Assert.Equal("## A\nuno\n_dos_", editor.Render());
        Assert.Equal(2, editor.ContarParrafos());
    }

    [Fact]
    public void ExportadorMarkdownConVariasLineas()
    {
        var editor = new Editor("Informe");
        editor.AgregarParrafo("a");
        editor.AgregarParrafo("b");

        Assert.Equal("# Informe\na\nb", editor.Exportar(new ExportadorMarkdown()));
    }

    [Fact]
    public void ExportadorHtmlEnvuelveCadaLineaYAnadePie()
    {
        var editor = new Editor("Informe");
        editor.AgregarParrafo("a");
        editor.AgregarParrafo("b");

        Assert.Equal(
            "<h1>Informe</h1>\n<p>a</p>\n<p>b</p>\n<!-- fin -->",
            editor.Exportar(new ExportadorHtml()));
    }

    [Fact]
    public void ExportarUnDocumentoVacio()
    {
        var editor = new Editor("T");

        Assert.Equal("# T\n", editor.Exportar(new ExportadorMarkdown()));
        Assert.Equal("<h1>T</h1>\n\n<!-- fin -->", editor.Exportar(new ExportadorHtml()));
    }

    [Fact]
    public void LaPlantillaLlamaEnElOrdenEncabezadoCuerpoPie()
    {
        var espia = new EspiaPie("P");

        var resultado = espia.Exportar("T", "texto");

        Assert.Equal(new[] { "encabezado", "cuerpo", "pie" }, espia.Llamadas);
        Assert.Equal("T\ntexto\nP", resultado);
    }

    [Fact]
    public void UnPieVacioNoAnadeLinea()
    {
        var espia = new EspiaPie("");

        Assert.Equal("T\ntexto", espia.Exportar("T", "texto"));
    }
}
