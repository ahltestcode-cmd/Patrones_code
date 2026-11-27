using System.Collections;

namespace Lab;

public class Nodo : IEnumerable<string>
{
    private readonly List<Nodo> _hijos = new();

    public string Nombre { get; }

    public Nodo(string nombre) => Nombre = nombre;

    public Nodo Agregar(Nodo hijo)
    {
        _hijos.Add(hijo);
        return this;
    }

    public IEnumerable<string> Profundidad()
    {
        yield return Nombre;
        foreach (var hijo in _hijos)
        {
            foreach (var nombre in hijo.Profundidad())
            {
                yield return nombre;
            }
        }
    }

    public IEnumerable<string> Anchura()
    {
        var cola = new Queue<Nodo>();
        cola.Enqueue(this);
        while (cola.Count > 0)
        {
            var nodo = cola.Dequeue();
            yield return nodo.Nombre;
            foreach (var hijo in nodo._hijos)
            {
                cola.Enqueue(hijo);
            }
        }
    }

    public IEnumerator<string> GetEnumerator() => Profundidad().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
