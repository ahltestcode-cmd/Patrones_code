using EditorDocumentos;

if (args.Contains("pruebas"))
{
    Pruebas.Ejecutar();
    return;
}

var editor = new Editor("Informe");
var intro = editor.AgregarSeccion("Introducción");
editor.AgregarParrafo("Hola mundo", intro);
editor.Formatear(0, "negrita", intro);
editor.Formatear(0, "cursiva", intro);
Console.WriteLine(editor.Exportar(new ExportadorMarkdown()));
editor.Deshacer();
Console.WriteLine(editor.Render());
editor.Rehacer();
Console.WriteLine(editor.Render());
