namespace Tienda;

public interface IPoliticaDescuento
{
    double Descuento(double importe);
}

public class DescuentoVip : IPoliticaDescuento
{
    public double Descuento(double importe) => importe > 100 ? 0.25 : 0.20;
}

public class DescuentoEstandar : IPoliticaDescuento
{
    public double Descuento(double importe) => importe >= 200 ? 0.05 : 0.0;
}

public class DescuentoEmpleado : IPoliticaDescuento
{
    public double Descuento(double importe) => 0.30;
}

public static class Politicas
{
    public static Dictionary<string, IPoliticaDescuento> PorDefecto() => new()
    {
        ["vip"] = new DescuentoVip(),
        ["estandar"] = new DescuentoEstandar(),
        ["empleado"] = new DescuentoEmpleado(),
    };
}
