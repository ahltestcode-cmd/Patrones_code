namespace Pedidos;

public static class PruebasNucleo
{
    public static void Ejecutar()
    {
        Comprobador.Comprobar("sin descuento", new SinDescuento().Aplicar(10.0) == 10.0);
        Comprobador.Comprobar("descuento porcentual", new DescuentoPorcentual(0.90).Aplicar(10.0) == 9.0);
    }
}
