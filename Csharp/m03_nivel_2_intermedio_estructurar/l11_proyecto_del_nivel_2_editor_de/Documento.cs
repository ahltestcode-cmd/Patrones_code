namespace EditorDocumentos;

public interface INodo
{
    string Render();
    int Contar();
}

public class Parrafo : INodo
{
    private readonly string _texto;

    public Parrafo(string texto)
    {
        _texto = texto;
    }

    public string Render() => _texto;

    public int Contar() => 1;
}

public class Seccion : INodo
{
    private readonly string _titulo;
    private readonly List<INodo> _hijos = new();

    public Seccion(string titulo)
    {
        _titulo = titulo;
    }

    public void Agregar(INodo nodo) => _hijos.Add(nodo);

    public void Quitar(INodo nodo) => _hijos.Remove(nodo);

    public INodo Obtener(int indice) => _hijos[indice];

    public void Reemplazar(int indice, INodo nodo) => _hijos[indice] = nodo;

    public string Render()
    {
        var lineas = new List<string>();
        if (_titulo != "")
        {
            lineas.Add("## " + _titulo);
        }
        foreach (var hijo in _hijos)
        {
            lineas.Add(hijo.Render());
        }
        return string.Join("\n", lineas);
    }

    public int Contar() => _hijos.Sum(h => h.Contar());
}
