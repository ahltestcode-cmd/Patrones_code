namespace Lab;

public interface IMemento
{
}

public class Editor
{
    private List<string> _lineas = new();

    public string Texto => string.Join(" ", _lineas);

    public void Escribir(string linea) => _lineas.Add(linea);

    public IMemento Guardar() => new Memento(new List<string>(_lineas));

    public void Restaurar(IMemento memento) =>
        _lineas = new List<string>(((Memento)memento).Lineas);

    private class Memento : IMemento
    {
        public List<string> Lineas { get; }

        public Memento(List<string> lineas) => Lineas = lineas;
    }
}

public class Historial
{
    private readonly Editor _editor;
    private readonly Stack<IMemento> _pila = new();

    public Historial(Editor editor) => _editor = editor;

    public void Guardar() => _pila.Push(_editor.Guardar());

    public bool Deshacer()
    {
        if (_pila.Count == 0) return false;
        _editor.Restaurar(_pila.Pop());
        return true;
    }
}
