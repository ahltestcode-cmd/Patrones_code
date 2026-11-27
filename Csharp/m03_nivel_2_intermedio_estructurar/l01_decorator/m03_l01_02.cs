using System;

interface IBebida
{
    string Descripcion();
    double Precio();
}

class Cafe : IBebida
{
    public string Descripcion() => "Café";
    public double Precio() => 2.0;
}

abstract class Decorador : IBebida
{
    protected readonly IBebida _bebida;
    protected Decorador(IBebida bebida) { _bebida = bebida; }

    public virtual string Descripcion() => _bebida.Descripcion();
    public virtual double Precio() => _bebida.Precio();
}

class Leche : Decorador
{
    public Leche(IBebida bebida) : base(bebida) { }
    public override string Descripcion() => _bebida.Descripcion() + ", leche";
    public override double Precio() => _bebida.Precio() + 0.5;
}

class Caramelo : Decorador
{
    public Caramelo(IBebida bebida) : base(bebida) { }
    public override string Descripcion() => _bebida.Descripcion() + ", caramelo";
    public override double Precio() => _bebida.Precio() + 0.75;
}

class Program
{
    static void Main()
    {
        IBebida bebida = new Caramelo(new Leche(new Cafe()));
        Console.WriteLine(bebida.Descripcion()); // Café, leche, caramelo
        Console.WriteLine(bebida.Precio());      // 3.25

        IBebida doble = new Caramelo(new Caramelo(new Cafe()));
        Console.WriteLine(doble.Descripcion());  // Café, caramelo, caramelo
        Console.WriteLine(doble.Precio());       // 3.5
    }
}
