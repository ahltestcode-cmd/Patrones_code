// Dentro de Main, reutilizando Editor, EscribirCommand e Historial
var editor = new Editor();
var h = new Historial();
string inicial = editor.Texto;

h.Ejecutar(new EscribirCommand(editor, "abc"));
System.Diagnostics.Debug.Assert(editor.Texto == "abc");
h.Deshacer();
System.Diagnostics.Debug.Assert(editor.Texto == inicial);
System.Diagnostics.Debug.Assert(h.Deshacer() == false);
Console.WriteLine("Pruebas OK"); // Pruebas OK
