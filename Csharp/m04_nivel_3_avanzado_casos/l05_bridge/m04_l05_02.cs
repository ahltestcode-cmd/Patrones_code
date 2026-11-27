using System;

interface IRenderizador
{
    string Renderizar(string nombre);
}

class RenderTexto : IRenderizador
{
    public string Renderizar(string nombre) => $"[texto] {nombre}";
}

class RenderVectorial : IRenderizador
{
    public string Renderizar(string nombre) => $"<svg>{nombre}</svg>";
}

abstract class Figura
{
    protected readonly IRenderizador renderizador;  // el puente

    protected Figura(IRenderizador renderizador)
    {
        this.renderizador = renderizador;
    }

    public abstract string Dibujar();
}

class Circulo : Figura
{
    public Circulo(IRenderizador r) : base(r) { }
    public override string Dibujar() => renderizador.Renderizar("circulo");
}

class Cuadrado : Figura
{
    public Cuadrado(IRenderizador r) : base(r) { }
    public override string Dibujar() => renderizador.Renderizar("cuadrado");
}

class Programa
{
    static void Main()
    {
        Figura[] figuras =
        {
            new Circulo(new RenderTexto()), new Cuadrado(new RenderTexto()),
            new Circulo(new RenderVectorial()), new Cuadrado(new RenderVectorial())
        };
        foreach (var f in figuras)
            Console.WriteLine(f.Dibujar());
        // [texto] circulo
        // [texto] cuadrado
        // <svg>circulo</svg>
        // <svg>cuadrado</svg>
    }
}
