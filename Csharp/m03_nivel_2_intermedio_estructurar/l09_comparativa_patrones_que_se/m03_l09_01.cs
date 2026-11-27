using System;

interface IDescuento // Strategy
{
    double Aplicar(double precio);
}

class SinDescuento : IDescuento
{
    public double Aplicar(double precio) => precio;
}

class DescuentoDiez : IDescuento
{
    public double Aplicar(double precio) => precio * 0.9;
}

class Compra
{
    public IDescuento Descuento { get; set; }

    public Compra(IDescuento descuento) { Descuento = descuento; }

    public double Total(double precio) => Descuento.Aplicar(precio);
}

interface IEstado // State
{
    void Pulsar(Lampara lampara);
}

class Apagada : IEstado
{
    public void Pulsar(Lampara lampara)
    {
        Console.WriteLine("Se enciende");
        lampara.Estado = new Encendida(); // el estado decide la transición
    }
}

class Encendida : IEstado
{
    public void Pulsar(Lampara lampara)
    {
        Console.WriteLine("Se apaga");
        lampara.Estado = new Apagada();
    }
}

class Lampara
{
    public IEstado Estado { get; set; } = new Apagada();

    public void Pulsar() => Estado.Pulsar(this);
}

class Programa
{
    static void Main()
    {
        var compra = new Compra(new SinDescuento());
        Console.WriteLine(compra.Total(100)); // 100
        compra.Descuento = new DescuentoDiez();
        Console.WriteLine(compra.Total(100)); // 90

        var lampara = new Lampara();
        lampara.Pulsar(); // Se enciende
        lampara.Pulsar(); // Se apaga
    }
}
