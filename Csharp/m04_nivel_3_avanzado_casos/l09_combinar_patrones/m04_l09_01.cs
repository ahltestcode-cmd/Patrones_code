using System;

public interface IRenderizador
{
    string Circulo(int x, int y, int r);
    string Rectangulo(int x, int y, int ancho, int alto);
}

public class RenderTexto : IRenderizador
{
    public string Circulo(int x, int y, int r) => $"circulo({x},{y},r={r})";
    public string Rectangulo(int x, int y, int ancho, int alto) => $"rect({x},{y},{ancho}x{alto})";
}

public abstract class Forma
{
    public int X { get; set; }
    public int Y { get; set; }
    protected readonly IRenderizador Renderizador; // el puente

    protected Forma(int x, int y, IRenderizador renderizador)
    {
        X = x;
        Y = y;
        Renderizador = renderizador;
    }

    // Copia superficial: el renderizador se comparte a propósito
    public Forma Clonar() => (Forma)MemberwiseClone();

    public abstract string Dibujar();
}

public class Circulo : Forma
{
    public int R { get; }
    public Circulo(int x, int y, int r, IRenderizador render) : base(x, y, render) { R = r; }
    public override string Dibujar() => Renderizador.Circulo(X, Y, R);
}

public class Rectangulo : Forma
{
    public int Ancho { get; }
    public int Alto { get; }
    public Rectangulo(int x, int y, int ancho, int alto, IRenderizador render) : base(x, y, render)
    {
        Ancho = ancho;
        Alto = alto;
    }
    public override string Dibujar() => Renderizador.Rectangulo(X, Y, Ancho, Alto);
}

public static class Programa1
{
    public static void Main()
    {
        var c = new Circulo(0, 0, 5, new RenderTexto());
        var copia = c.Clonar();
        copia.X = 10;
        Console.WriteLine(c.Dibujar());      // circulo(0,0,r=5)
        Console.WriteLine(copia.Dibujar());  // circulo(10,0,r=5)
        Console.WriteLine(ReferenceEquals(c, copia)); // False
    }
}
