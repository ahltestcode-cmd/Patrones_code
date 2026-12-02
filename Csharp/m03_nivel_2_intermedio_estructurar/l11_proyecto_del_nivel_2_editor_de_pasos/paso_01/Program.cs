using EditorDocumentos;

var raiz = new Seccion("");
var intro = new Seccion("Introducción");
intro.Agregar(new Parrafo("uno"));
intro.Agregar(new Parrafo("dos"));
raiz.Agregar(intro);
raiz.Agregar(new Parrafo("tres"));
Console.WriteLine(raiz.Render());
Console.WriteLine(raiz.Contar());
