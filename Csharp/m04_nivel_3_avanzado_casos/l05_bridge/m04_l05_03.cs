using System;
using System.Collections.Generic;

interface IRenderizador
{
    string Renderizar(string nombre);
}

abstract class Figura
{
    protected readonly IRenderizador renderizador;
    protected Figura(IRenderizador r) { renderizador = r; }
    public abstract string Dibujar();
}

class Circulo : Figura
{
    public Circulo(IRenderizador r) : base(r) { }
    public override string Dibujar() => renderizador.Renderizar("circulo");
}

class RenderEspia : IRenderizador
{
    public List<string> Recibidos = new List<string>();

    public string Renderizar(string nombre)
    {
        Recibidos.Add(nombre);
        return "ok";
    }
}

class Programa
{
    static void Main()
    {
        var espia = new RenderEspia();
        string resultado = new Circulo(espia).Dibujar();
        if (resultado != "ok" || espia.Recibidos.Count != 1 || espia.Recibidos[0] != "circulo")
            throw new Exception("Fallo");
        Console.WriteLine("Prueba superada");  // Prueba superada
    }
}
