using System;
using System.Collections;
using System.Collections.Generic;

public interface IVisitanteForma
{
    double VisitarCirculo(CirculoV c);
    double VisitarRectangulo(RectanguloV r);
}

public class CirculoV : Circulo
{
    public CirculoV(int x, int y, int r, IRenderizador render) : base(x, y, r, render) { }
    public double Aceptar(IVisitanteForma v) => v.VisitarCirculo(this);
}

public class RectanguloV : Rectangulo
{
    public RectanguloV(int x, int y, int an, int al, IRenderizador render) : base(x, y, an, al, render) { }
    public double Aceptar(IVisitanteForma v) => v.VisitarRectangulo(this);
}

public class CalculaArea : IVisitanteForma
{
    public double VisitarCirculo(CirculoV c) => Math.Round(Math.PI * c.R * c.R, 2);
    public double VisitarRectangulo(RectanguloV r) => r.Ancho * r.Alto;
}

public class Lienzo : IEnumerable<Forma>
{
    private readonly List<Forma> _formas = new List<Forma>(); // detalle oculto
    public void Agregar(Forma forma) => _formas.Add(forma);
    public IEnumerator<Forma> GetEnumerator() => _formas.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class Programa2
{
    public static void Main()
    {
        var lienzo = new Lienzo();
        var render = new RenderTexto();
        lienzo.Agregar(new CirculoV(0, 0, 2, render));
        lienzo.Agregar(new RectanguloV(1, 1, 3, 4, render));

        var area = new CalculaArea();
        foreach (var forma in lienzo)
        {
            double a = forma switch
            {
                CirculoV c => c.Aceptar(area),
                RectanguloV r => r.Aceptar(area),
                _ => 0
            };
            Console.WriteLine($"{forma.Dibujar()} {a}");
        }
        // circulo(0,0,r=2) 12,57   (la coma depende de la cultura)
        // rect(1,1,3x4) 12
    }
}
