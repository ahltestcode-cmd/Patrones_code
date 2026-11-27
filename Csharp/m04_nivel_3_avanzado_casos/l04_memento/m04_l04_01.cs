using System;

class Editor
{
    public string Texto = ""; // hay que hacerlo público para poder copiarlo
    public int Cursor = 0;

    public void Escribir(string s)
    {
        Texto += s;
        Cursor = Texto.Length;
    }
}

class Programa
{
    static void Main()
    {
        var editor = new Editor();
        editor.Escribir("Hola");
        var copia = (editor.Texto, editor.Cursor);
        editor.Escribir(" mundo");
        (editor.Texto, editor.Cursor) = copia;
        Console.WriteLine(editor.Texto); // Hola
    }
}
