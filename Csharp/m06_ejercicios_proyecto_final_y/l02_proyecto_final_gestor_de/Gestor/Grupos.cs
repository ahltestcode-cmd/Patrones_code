namespace Gestor;

public class Grupo : IComponente
{
    private readonly List<IComponente> _hijos = new();

    public string Titulo { get; }

    public Grupo(string titulo, IEnumerable<IComponente>? hijos = null)
    {
        Titulo = titulo;
        if (hijos != null) _hijos.AddRange(hijos);
    }

    public void Agregar(IComponente hijo) => _hijos.Add(hijo);

    public int Pendientes() => _hijos.Sum(h => h.Pendientes());

    public IEnumerable<Tarea> Recorrer()
    {
        foreach (var hijo in _hijos)
            foreach (var tarea in hijo.Recorrer())
                yield return tarea;
    }
}
