namespace EditorDocumentos;

public abstract class Formato : INodo
{
    protected readonly INodo Nodo;

    protected Formato(INodo nodo)
    {
        Nodo = nodo;
    }

    public abstract string Render();

    public int Contar() => Nodo.Contar();
}

public class Negrita : Formato
{
    public Negrita(INodo nodo) : base(nodo) { }

    public override string Render() => "**" + Nodo.Render() + "**";
}

public class Cursiva : Formato
{
    public Cursiva(INodo nodo) : base(nodo) { }

    public override string Render() => "_" + Nodo.Render() + "_";
}
