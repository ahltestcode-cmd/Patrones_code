namespace EditorDocumentos;

public interface IComando
{
    void Ejecutar();
    void Deshacer();
}

public class AgregarNodo : IComando
{
    private readonly Seccion _seccion;
    private readonly INodo _nodo;

    public AgregarNodo(Seccion seccion, INodo nodo)
    {
        _seccion = seccion;
        _nodo = nodo;
    }

    public void Ejecutar() => _seccion.Agregar(_nodo);

    public void Deshacer() => _seccion.Quitar(_nodo);
}

public class AplicarFormato : IComando
{
    private readonly Seccion _seccion;
    private readonly int _indice;
    private readonly Func<INodo, INodo> _fabrica;
    private INodo? _anterior;

    public AplicarFormato(Seccion seccion, int indice, Func<INodo, INodo> fabrica)
    {
        _seccion = seccion;
        _indice = indice;
        _fabrica = fabrica;
    }

    public void Ejecutar()
    {
        _anterior = _seccion.Obtener(_indice);
        _seccion.Reemplazar(_indice, _fabrica(_anterior));
    }

    public void Deshacer() => _seccion.Reemplazar(_indice, _anterior!);
}

public class Historial
{
    private readonly Stack<IComando> _porDeshacer = new();
    private readonly Stack<IComando> _porRehacer = new();

    public void Ejecutar(IComando comando)
    {
        comando.Ejecutar();
        _porDeshacer.Push(comando);
        _porRehacer.Clear();
    }

    public bool Deshacer()
    {
        if (_porDeshacer.Count == 0)
        {
            return false;
        }
        var comando = _porDeshacer.Pop();
        comando.Deshacer();
        _porRehacer.Push(comando);
        return true;
    }

    public bool Rehacer()
    {
        if (_porRehacer.Count == 0)
        {
            return false;
        }
        var comando = _porRehacer.Pop();
        comando.Ejecutar();
        _porDeshacer.Push(comando);
        return true;
    }
}
