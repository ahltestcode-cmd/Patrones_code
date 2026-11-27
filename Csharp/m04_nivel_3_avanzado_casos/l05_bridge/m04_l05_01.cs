using System;

class Circulo
{
    public virtual void Dibujar() => throw new NotImplementedException();
}

class CirculoTexto : Circulo
{
    public override void Dibujar() => Console.WriteLine("(o) circulo en texto");
}

class CirculoVectorial : Circulo
{
    public override void Dibujar() => Console.WriteLine("<circle/> circulo vectorial");
}

class Programa
{
    static void Main()
    {
        new CirculoTexto().Dibujar();      // (o) circulo en texto
        new CirculoVectorial().Dibujar();  // <circle/> circulo vectorial
    }
}
