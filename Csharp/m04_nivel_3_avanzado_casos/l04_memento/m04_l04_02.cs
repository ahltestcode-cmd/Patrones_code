using System;

public interface IMemento { }

public class Editor
{
    private string _texto = "";
    private int _cursor = 0;

    public void Escribir(string s)
    {
        _texto += s;
        _cursor = _texto.Length;
    }

    public IMemento Guardar() => new MementoEditor(_texto, _cursor);

    public void Restaurar(IMemento memento)
    {
        var m = (MementoEditor)memento;
        _texto = m.Texto;
        _cursor = m.Cursor;
    }

    public override string ToString() => $"'{_texto}' (cursor {_cursor})";

    // Clase anidada privada: solo Editor puede ver su contenido
    private class MementoEditor : IMemento
    {
        public string Texto { get; }
        public int Cursor { get; }

        public MementoEditor(string texto, int cursor)
        {
            Texto = texto;
            Cursor = cursor;
        }
    }
}

class Programa
{
    static void Main()
    {
        var editor = new Editor();
        editor.Escribir("Hola");
        IMemento punto = editor.Guardar();
        editor.Escribir(" mundo");
        Console.WriteLine(editor);  // 'Hola mundo' (cursor 10)
        editor.Restaurar(punto);
        Console.WriteLine(editor);  // 'Hola' (cursor 4)
    }
}
