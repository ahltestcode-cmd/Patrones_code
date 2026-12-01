using Lab;

namespace Lab.Tests;

public class ValidacionesTests
{
    [Fact]
    public void RegistroValidoDevuelveNull()
    {
        Assert.Null(Validaciones.CrearCadena().Validar(new Registro("Ana", "a@b.com", 30)));
    }

    [Fact]
    public void NombreVacioOSoloEspaciosFalla()
    {
        var cadena = Validaciones.CrearCadena();
        Assert.Equal("El nombre es obligatorio", cadena.Validar(new Registro("", "a@b.com", 30)));
        Assert.Equal("El nombre es obligatorio", cadena.Validar(new Registro("  ", "a@b.com", 30)));
    }

    [Fact]
    public void EmailSinArrobaFalla()
    {
        Assert.Equal("El email no es válido",
            Validaciones.CrearCadena().Validar(new Registro("Ana", "ab.com", 30)));
    }

    [Fact]
    public void EdadMenorQue18FallaYDieciochoEsValida()
    {
        var cadena = Validaciones.CrearCadena();
        Assert.Equal("Edad mínima: 18", cadena.Validar(new Registro("Ana", "a@b.com", 17)));
        Assert.Null(cadena.Validar(new Registro("Ana", "a@b.com", 18)));
    }

    [Fact]
    public void ConVariosErroresGanaElPrimero()
    {
        var cadena = Validaciones.CrearCadena();
        Assert.Equal("El nombre es obligatorio", cadena.Validar(new Registro("", "x", 5)));
        Assert.Equal("El email no es válido", cadena.Validar(new Registro("Ana", "x", 5)));
    }

    [Fact]
    public void ManejadorAisladoNoConsultaOtrasReglas()
    {
        var edad = new EdadMinima(21);
        Assert.Equal("Edad mínima: 21", edad.Validar(new Registro("", "x", 20)));
        Assert.Null(edad.Validar(new Registro("", "x", 21)));
    }

    [Fact]
    public void EnlazarDevuelveElManejadorRecibido()
    {
        var a = new NombreObligatorio();
        var b = new EmailValido();
        Assert.Same(b, a.Enlazar(b));
    }
}

public class HistorialTests
{
    [Fact]
    public void DeshacerRestauraElEstadoAnterior()
    {
        var editor = new Editor();
        var historial = new Historial(editor);
        editor.Escribir("a");
        historial.Guardar();
        editor.Escribir("b");
        Assert.Equal("a b", editor.Texto);
        Assert.True(historial.Deshacer());
        Assert.Equal("a", editor.Texto);
    }

    [Fact]
    public void DeshacerEnVariosNiveles()
    {
        var editor = new Editor();
        var historial = new Historial(editor);
        foreach (var palabra in new[] { "a", "b", "c" })
        {
            historial.Guardar();
            editor.Escribir(palabra);
        }
        Assert.Equal("a b c", editor.Texto);
        Assert.True(historial.Deshacer());
        Assert.Equal("a b", editor.Texto);
        Assert.True(historial.Deshacer());
        Assert.Equal("a", editor.Texto);
        Assert.True(historial.Deshacer());
        Assert.Equal("", editor.Texto);
        Assert.False(historial.Deshacer());
    }

    [Fact]
    public void DeshacerSinHistorialDevuelveFalsoYNoRompeNada()
    {
        var editor = new Editor();
        editor.Escribir("a");
        Assert.False(new Historial(editor).Deshacer());
        Assert.Equal("a", editor.Texto);
    }

    [Fact]
    public void LaInstantaneaNoCambiaSiElEditorSigueEscribiendo()
    {
        var editor = new Editor();
        editor.Escribir("a");
        var foto = editor.Guardar();
        editor.Escribir("b");
        editor.Restaurar(foto);
        Assert.Equal("a", editor.Texto);

        // Tras restaurar, seguir escribiendo tampoco debe alterar la foto.
        editor.Escribir("c");
        editor.Restaurar(foto);
        Assert.Equal("a", editor.Texto);
    }
}

public class ArbolTests
{
    private static Nodo CrearArbol()
    {
        var raiz = new Nodo("docs");
        raiz.Agregar(new Nodo("a").Agregar(new Nodo("a1")).Agregar(new Nodo("a2"))).Agregar(new Nodo("b"));
        return raiz;
    }

    [Fact]
    public void ProfundidadEsPreorden()
    {
        Assert.Equal(new[] { "docs", "a", "a1", "a2", "b" }, CrearArbol().Profundidad().ToArray());
    }

    [Fact]
    public void ElRecorridoPorDefectoEsEnProfundidad()
    {
        var nombres = new List<string>();
        foreach (var nombre in CrearArbol())
        {
            nombres.Add(nombre);
        }
        Assert.Equal(new[] { "docs", "a", "a1", "a2", "b" }, nombres);
    }

    [Fact]
    public void AnchuraRecorreporNiveles()
    {
        Assert.Equal(new[] { "docs", "a", "b", "a1", "a2" }, CrearArbol().Anchura().ToArray());
    }

    [Fact]
    public void UnSoloNodoSeRecorreEnAmbosOrdenes()
    {
        var solo = new Nodo("solo");
        Assert.Equal(new[] { "solo" }, solo.ToArray());
        Assert.Equal(new[] { "solo" }, solo.Anchura().ToArray());
    }

    [Fact]
    public void DosRecorridosSimultaneosSonIndependientes()
    {
        var raiz = CrearArbol();
        using var primero = raiz.GetEnumerator();
        using var segundo = raiz.GetEnumerator();
        Assert.True(primero.MoveNext());
        Assert.True(primero.MoveNext());
        Assert.True(segundo.MoveNext());
        Assert.Equal("a", primero.Current);
        Assert.Equal("docs", segundo.Current);
    }

    [Fact]
    public void AgregarDevuelveElPropioNodo()
    {
        var raiz = new Nodo("r");
        Assert.Same(raiz, raiz.Agregar(new Nodo("h")));
    }
}
