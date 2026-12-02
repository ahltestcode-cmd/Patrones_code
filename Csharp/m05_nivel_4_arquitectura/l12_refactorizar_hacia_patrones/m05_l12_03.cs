using System;
using System.Collections.Generic;

public interface IDescuento
{
    double Aplicar(double precio);
}

public class SinDescuento : IDescuento
{
    public double Aplicar(double precio) => precio;
}

public class DescuentoVip : IDescuento
{
    public double Aplicar(double precio) => precio * 0.8;
}

public class DescuentoEmpleado : IDescuento
{
    public double Aplicar(double precio) => precio * 0.5;
}

public static class Precios
{
    static readonly Dictionary<string, IDescuento> Descuentos = new()
    {
        ["normal"] = new SinDescuento(),
        ["vip"] = new DescuentoVip(),
        ["empleado"] = new DescuentoEmpleado(),
    };

    public static double PrecioFinal(double precio, string tipo)
    {
        if (!Descuentos.TryGetValue(tipo, out var descuento))
            throw new ArgumentException($"Tipo desconocido: {tipo}");
        return descuento.Aplicar(precio);
    }
}
