namespace Lab;

public static class Pruebas
{
    private static void Comprobar(bool condicion, string mensaje)
    {
        if (!condicion) throw new Exception("Fallo: " + mensaje);
    }

    private static Nodo CrearArbol()
    {
        var raiz = new Nodo("docs");
        raiz.Agregar(new Nodo("a").Agregar(new Nodo("a1")).Agregar(new Nodo("a2"))).Agregar(new Nodo("b"));
        return raiz;
    }

    public static void Ejecutar()
    {
        var cadena = Validaciones.CrearCadena();
        Comprobar(cadena.Validar(new Registro("Ana", "a@b.com", 30)) == null, "registro válido");
        Comprobar(cadena.Validar(new Registro(" ", "a@b.com", 30)) == "El nombre es obligatorio", "nombre");
        Comprobar(cadena.Validar(new Registro("Ana", "ab.com", 30)) == "El email no es válido", "email");
        Comprobar(cadena.Validar(new Registro("Ana", "a@b.com", 17)) == "Edad mínima: 18", "edad");
        Comprobar(cadena.Validar(new Registro("", "x", 1)) == "El nombre es obligatorio", "gana el primer error");
        Comprobar(new EdadMinima(21).Validar(new Registro("Ana", "a@b.com", 20)) == "Edad mínima: 21", "manejador aislado");

        var editor = new Editor();
        var historial = new Historial(editor);
        Comprobar(!historial.Deshacer(), "deshacer sin historial");
        foreach (var palabra in new[] { "a", "b", "c" })
        {
            historial.Guardar();
            editor.Escribir(palabra);
        }
        historial.Deshacer();
        historial.Deshacer();
        Comprobar(editor.Texto == "a", "deshacer varios niveles");

        var otro = new Editor();
        otro.Escribir("a");
        var foto = otro.Guardar();
        otro.Escribir("b");
        otro.Restaurar(foto);
        Comprobar(otro.Texto == "a", "la foto no cambia");

        var raiz = CrearArbol();
        Comprobar(string.Join(",", raiz) == "docs,a,a1,a2,b", "profundidad");
        Comprobar(string.Join(",", raiz.Anchura()) == "docs,a,b,a1,a2", "anchura");
        Comprobar(string.Join(",", new Nodo("solo")) == "solo", "un solo nodo");

        using var primero = raiz.GetEnumerator();
        using var segundo = raiz.GetEnumerator();
        primero.MoveNext();
        primero.MoveNext();
        segundo.MoveNext();
        Comprobar(primero.Current == "a" && segundo.Current == "docs", "recorridos independientes");

        Console.WriteLine("Pruebas OK");
    }
}
