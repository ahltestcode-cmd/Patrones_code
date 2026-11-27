namespace Ejercicios;

public interface ITexto
{
    string Render();
}

public class TextoSimple : ITexto
{
    private readonly string _contenido;

    public TextoSimple(string contenido)
    {
        _contenido = contenido;
    }

    public string Render() => _contenido;
}

public abstract class DecoradorTexto : ITexto
{
    protected readonly ITexto Interno;

    protected DecoradorTexto(ITexto interno)
    {
        Interno = interno;
    }

    public abstract string Render();
}

public class Corchetes : DecoradorTexto
{
    public Corchetes(ITexto interno) : base(interno) { }

    public override string Render() => $"[{Interno.Render()}]";
}

public class Exclamacion : DecoradorTexto
{
    public Exclamacion(ITexto interno) : base(interno) { }

    public override string Render() => $"{Interno.Render()}!";
}
