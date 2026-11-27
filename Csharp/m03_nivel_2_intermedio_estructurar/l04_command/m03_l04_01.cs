using System;

class Editor
{
    public string Texto = "";
}

class Program
{
    static void Main()
    {
        var editor = new Editor();
        editor.Texto += "Hola";
        editor.Texto += " mundo";
        Console.WriteLine(editor.Texto); // Hola mundo
        // ¿Cómo deshacemos " mundo"? No guardamos qué se hizo.
    }
}
