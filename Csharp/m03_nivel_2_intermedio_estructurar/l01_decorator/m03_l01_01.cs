using System;

class Cafe
{
    public virtual string Descripcion() => "Café";
    public virtual double Precio() => 2.0;
}

class CafeConLeche : Cafe
{
    public override string Descripcion() => "Café, leche";
    public override double Precio() => 2.5;
}

class CafeConLecheYCaramelo : CafeConLeche
{
    public override string Descripcion() => "Café, leche, caramelo";
    public override double Precio() => 3.0;
}

class Program
{
    static void Main()
    {
        Console.WriteLine(new CafeConLecheYCaramelo().Descripcion()); // Café, leche, caramelo
    }
}
