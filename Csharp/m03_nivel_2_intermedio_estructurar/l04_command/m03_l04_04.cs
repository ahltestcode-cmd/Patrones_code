using System;
using System.Collections.Generic;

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

class Historial // Invoker
{
    private readonly Stack<ICommand> _deshacer = new();
    private readonly Stack<ICommand> _rehacer = new();

    public void Ejecutar(ICommand cmd)
    {
        cmd.Execute();
        _deshacer.Push(cmd);
        _rehacer.Clear();
    }

    public bool Deshacer()
    {
        if (_deshacer.Count == 0) return false;
        var cmd = _deshacer.Pop();
        cmd.Undo();
        _rehacer.Push(cmd);
        return true;
    }

    public bool Rehacer()
    {
        if (_rehacer.Count == 0) return false;
        var cmd = _rehacer.Pop();
        cmd.Execute();
        _deshacer.Push(cmd);
        return true;
    }
}

class Program
{
    static void Main()
    {
        var editor = new Editor();
        var h = new Historial();
        h.Ejecutar(new EscribirCommand(editor, "Hola"));
        h.Ejecutar(new EscribirCommand(editor, " mundo"));
        Console.WriteLine(editor.Texto); // Hola mundo
        h.Deshacer();
        Console.WriteLine(editor.Texto); // Hola
        h.Rehacer();
        Console.WriteLine(editor.Texto); // Hola mundo
        h.Deshacer();
        h.Ejecutar(new EscribirCommand(editor, "!"));
        Console.WriteLine(editor.Texto); // Hola!
        Console.WriteLine(h.Rehacer());  // False
    }
}
