using System;
using System.Collections.Generic;
using System.Linq;

var c = new Carrito(new DiezPorCiento());
c.Anadir(50);
c.Anadir(50);
Console.WriteLine(c.Total());  // 90
Console.WriteLine(new Carrito(new SinDescuento()).Total());  // 0

interface IDescuento
{
    decimal Aplicar(decimal importe);
}

class SinDescuento : IDescuento
{
    public decimal Aplicar(decimal importe) => importe;
}

class DiezPorCiento : IDescuento
{
    public decimal Aplicar(decimal importe) => importe * 0.9m;
}

class Carrito
{
    private readonly List<decimal> _precios = new();
    private readonly IDescuento _descuento;

    public Carrito(IDescuento descuento) { _descuento = descuento; }

    public void Anadir(decimal precio) => _precios.Add(precio);

    public decimal Total() => _descuento.Aplicar(_precios.Sum());
}
