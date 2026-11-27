using System;
using System.Collections.Generic;

public class Historial
{
    private readonly Editor _editor;
    private readonly Stack<IMemento> _mementos = new Stack<IMemento>();

    public Historial(Editor editor)
    {
        _editor = editor;
    }

    public void Guardar() => _mementos.Push(_editor.Guardar());

    public void Deshacer()
    {
        if (_mementos.Count > 0)
            _editor.Restaurar(_mementos.Pop());
    }
}

class Programa
{
    static void Main()
    {
        var editor = new Editor();
        var historial = new Historial(editor);

        historial.Guardar();         // estado vacío
        editor.Escribir("Uno");
        historial.Guardar();         // estado 'Uno'
        editor.Escribir(" Dos");
        Console.WriteLine(editor);   // 'Uno Dos' (cursor 7)

        historial.Deshacer();
        Console.WriteLine(editor);   // 'Uno' (cursor 3)
        historial.Deshacer();
        Console.WriteLine(editor);   // '' (cursor 0)
        historial.Deshacer();        // pila vacía: no hace nada
        Console.WriteLine(editor);   // '' (cursor 0)
    }
}
