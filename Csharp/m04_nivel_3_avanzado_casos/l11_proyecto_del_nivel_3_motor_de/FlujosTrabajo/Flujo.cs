using System.Collections;

namespace FlujosTrabajo;

public class Flujo : IEnumerable<Paso>
{
    private readonly List<Paso> _pasos = new();

    public string Nombre { get; private set; }
    public int Cantidad => _pasos.Count;

    public Flujo(string nombre)
    {
        Nombre = nombre;
    }

    public Flujo Agregar(Paso paso)
    {
        _pasos.Add(paso);
        return this;
    }

    public IEnumerator<Paso> GetEnumerator()
    {
        foreach (var paso in _pasos)
        {
            yield return paso;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Paso> Inverso()
    {
        for (var i = _pasos.Count - 1; i >= 0; i--)
        {
            yield return _pasos[i];
        }
    }

    public List<string> Aceptar(IVisitante visitante)
    {
        var resultados = new List<string>();
        foreach (var paso in this)
        {
            resultados.Add(paso.Aceptar(visitante));
        }
        return resultados;
    }

    public Flujo Clonar(string nombre)
    {
        var copia = new Flujo(nombre);
        copia._pasos.AddRange(_pasos);
        return copia;
    }
}
