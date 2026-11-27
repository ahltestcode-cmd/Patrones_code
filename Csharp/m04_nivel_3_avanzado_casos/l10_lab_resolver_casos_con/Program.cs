using Lab;

Console.WriteLine("Caso 1: validaciones");
var cadena = Validaciones.CrearCadena();
var registros = new[]
{
    new Registro("Ana", "ana@correo.com", 30),
    new Registro("", "x", 5),
    new Registro("Ana", "ana.correo.com", 30),
    new Registro("Ana", "ana@correo.com", 15),
};
foreach (var r in registros)
{
    Console.WriteLine(cadena.Validar(r) ?? "OK");
}

Console.WriteLine("Caso 2: historial");
var editor = new Editor();
var historial = new Historial(editor);
historial.Guardar();
editor.Escribir("hola");
historial.Guardar();
editor.Escribir("mundo");
Console.WriteLine(editor.Texto);
historial.Deshacer();
Console.WriteLine(editor.Texto);

Console.WriteLine("Caso 3: árbol");
var raiz = new Nodo("docs");
raiz.Agregar(new Nodo("a").Agregar(new Nodo("a1")).Agregar(new Nodo("a2"))).Agregar(new Nodo("b"));
Console.WriteLine(string.Join(", ", raiz));
Console.WriteLine(string.Join(", ", raiz.Anchura()));

Pruebas.Ejecutar();
