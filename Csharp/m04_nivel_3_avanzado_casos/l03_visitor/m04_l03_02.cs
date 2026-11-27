using System.Collections.Generic;

public interface IVisitante
{
    int VisitarArchivo(Archivo archivo);
    int VisitarCarpeta(Carpeta carpeta);
}

public interface IElemento
{
    int Aceptar(IVisitante visitante);
}

public class Archivo : IElemento
{
    public string Nombre { get; }
    public int Tamano { get; }

    public Archivo(string nombre, int tamano)
    {
        Nombre = nombre;
        Tamano = tamano;
    }

    public int Aceptar(IVisitante visitante) => visitante.VisitarArchivo(this);
}

public class Carpeta : IElemento
{
    public string Nombre { get; }
    public List<IElemento> Hijos { get; }

    public Carpeta(string nombre, IEnumerable<IElemento> hijos)
    {
        Nombre = nombre;
        Hijos = new List<IElemento>(hijos);
    }

    public int Aceptar(IVisitante visitante) => visitante.VisitarCarpeta(this);
}
