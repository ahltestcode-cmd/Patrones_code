namespace EditorDocumentos;

class Espia : Exportador
{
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
        return "";
    }
}

public static class Pruebas
{
    private static int _total;

    private static void Igual<T>(T esperado, T real)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, real))
        {
            throw new Exception($"Esperado '{esperado}' y obtenido '{real}'");
        }
    }

    private static void Correr(string nombre, Action prueba)
    {
        try
        {
            prueba();
        }
        catch (Exception ex)
        {
            throw new Exception($"Falla la prueba {nombre}: {ex.Message}");
        }
        _total++;
    }

    public static void Ejecutar()
    {
        Correr("arbol", () =>
        {
            var editor = new Editor("T");
            var seccion = editor.AgregarSeccion("A");
            editor.AgregarParrafo("uno", seccion);
            editor.AgregarParrafo("dos", seccion);
            editor.AgregarParrafo("tres");
            Igual(3, editor.ContarParrafos());
            Igual("## A\nuno\ndos\ntres", editor.Render());
        });
        Correr("formatos en orden", () =>
        {
            var uno = new Editor("T");
            uno.AgregarParrafo("Hola");
            uno.Formatear(0, "negrita");
            uno.Formatear(0, "cursiva");
            Igual("_**Hola**_", uno.Render());
            var otro = new Editor("T");
            otro.AgregarParrafo("Hola");
            otro.Formatear(0, "cursiva");
            otro.Formatear(0, "negrita");
            Igual("**_Hola_**", otro.Render());
        });
        Correr("deshacer y rehacer agregar", () =>
        {
            var editor = new Editor("T");
            editor.AgregarParrafo("a");
            editor.AgregarParrafo("b");
            Igual(true, editor.Deshacer());
            Igual("a", editor.Render());
            Igual(true, editor.Rehacer());
            Igual("a\nb", editor.Render());
        });
        Correr("deshacer formato", () =>
        {
            var editor = new Editor("T");
            editor.AgregarParrafo("Hola");
            editor.Formatear(0, "negrita");
            editor.Deshacer();
            Igual("Hola", editor.Render());
        });
        Correr("nueva accion vacia rehacer", () =>
        {
            var editor = new Editor("T");
            editor.AgregarParrafo("a");
            editor.Deshacer();
            editor.AgregarParrafo("b");
            Igual(false, editor.Rehacer());
            Igual("b", editor.Render());
        });
        Correr("deshacer sin historial", () =>
        {
            Igual(false, new Editor("T").Deshacer());
        });
        Correr("formato desconocido", () =>
        {
            var editor = new Editor("T");
            editor.AgregarParrafo("Hola");
            var lanzo = false;
            try
            {
                editor.Formatear(0, "subrayado");
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Igual(true, lanzo);
        });
        Correr("exportador markdown", () =>
        {
            var editor = new Editor("Informe");
            editor.AgregarParrafo("Hola");
            Igual("# Informe\nHola", editor.Exportar(new ExportadorMarkdown()));
        });
        Correr("exportador html", () =>
        {
            var editor = new Editor("Informe");
            editor.AgregarParrafo("Hola");
            Igual("<h1>Informe</h1>\n<p>Hola</p>\n<!-- fin -->", editor.Exportar(new ExportadorHtml()));
        });
        Correr("plantilla respeta el orden", () =>
        {
            var espia = new Espia();
            espia.Exportar("T", "texto");
            Igual("encabezado,cuerpo,pie", string.Join(",", espia.Llamadas));
        });
        Console.WriteLine($"OK: {_total} pruebas superadas");
    }
}
