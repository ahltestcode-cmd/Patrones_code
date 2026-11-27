using System;

interface ITexto
{
    string Leer();
}

class Documento : ITexto
{
    public string Leer()
    {
        Console.WriteLine("Leyendo del disco");
        return "hola";
    }
}

class Mayusculas : ITexto // Decorator: añade comportamiento
{
    private readonly ITexto _interno;

    public Mayusculas(ITexto interno) { _interno = interno; }

    public string Leer() => _interno.Leer().ToUpper(); // siempre delega
}

class ConCache : ITexto // Proxy: controla el acceso
{
    private readonly ITexto _real;
    private string _guardado;

    public ConCache(ITexto real) { _real = real; }

    public string Leer()
    {
        _guardado ??= _real.Leer(); // delega solo la primera vez
        return _guardado;
    }
}

class Programa
{
    static void Main()
    {
        Console.WriteLine(new Mayusculas(new Documento()).Leer());
        // Leyendo del disco
        // HOLA

        var cache = new ConCache(new Documento());
        cache.Leer(); // Leyendo del disco
        cache.Leer(); // no imprime nada: no delegó
    }
}
