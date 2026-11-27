using System;

interface IDocumento
{
    string Leer();
    void Borrar();
}

class DocumentoReal : IDocumento
{
    public bool Borrado { get; private set; }
    public string Leer() => "contenido";
    public void Borrar() { Borrado = true; }
}

class ProxyProteccion : IDocumento
{
    private readonly IDocumento _real;
    private readonly string _rol;

    public ProxyProteccion(IDocumento real, string rol)
    {
        _real = real;
        _rol = rol;
    }

    public string Leer() => _real.Leer();

    public void Borrar()
    {
        if (_rol != "admin")
            throw new UnauthorizedAccessException("Solo un admin puede borrar");
        _real.Borrar();
    }
}

class Program
{
    static void Main()
    {
        var doc = new DocumentoReal();
        IDocumento invitado = new ProxyProteccion(doc, "invitado");
        Console.WriteLine(invitado.Leer()); // contenido
        try { invitado.Borrar(); }
        catch (UnauthorizedAccessException e) { Console.WriteLine(e.Message); } // Solo un admin puede borrar
        Console.WriteLine(doc.Borrado); // False
        new ProxyProteccion(doc, "admin").Borrar();
        Console.WriteLine(doc.Borrado); // True
    }
}
