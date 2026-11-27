using System;

class Editor
{
    public string Texto = "";
}

interface ICommand
{
    void Execute();
    void Undo();
}

class EscribirCommand : ICommand
{
    private readonly Editor _editor;
    private readonly string _fragmento;

    public EscribirCommand(Editor editor, string fragmento)
    {
        _editor = editor;
        _fragmento = fragmento;
    }

    public void Execute() => _editor.Texto += _fragmento;

    public void Undo() =>
        _editor.Texto = _editor.Texto.Substring(0, _editor.Texto.Length - _fragmento.Length);
}

class BorrarCommand : ICommand
{
    private readonly Editor _editor;
    private readonly int _n;
    private string _borrado = "";

    public BorrarCommand(Editor editor, int n)
    {
        _editor = editor;
        _n = n;
    }

    public void Execute()
    {
        int inicio = _editor.Texto.Length - _n;
        _borrado = _editor.Texto.Substring(inicio);
        _editor.Texto = _editor.Texto.Substring(0, inicio);
    }

    public void Undo() => _editor.Texto += _borrado;
}

class Program
{
    static void Main()
    {
        var editor = new Editor();
        new EscribirCommand(editor, "Hola mundo").Execute();
        var borrar = new BorrarCommand(editor, 6);
        borrar.Execute();
        Console.WriteLine(editor.Texto); // Hola
        borrar.Undo();
        Console.WriteLine(editor.Texto); // Hola mundo
    }
}
