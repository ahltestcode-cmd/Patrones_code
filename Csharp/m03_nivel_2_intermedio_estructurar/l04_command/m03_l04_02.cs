using System;

class Editor // Receiver
{
    public string Texto = "";
}

interface ICommand
{
    void Execute();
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
}

class Program
{
    static void Main()
    {
        var editor = new Editor();
        ICommand cmd = new EscribirCommand(editor, "Hola");
        Console.WriteLine($"'{editor.Texto}'"); // ''
        cmd.Execute();
        Console.WriteLine(editor.Texto);        // Hola
    }
}
