namespace Lab;

public static class PruebasDescuentos
{
    private class Falso : IDescuento
    {
        public decimal Aplicar(decimal importe) => 42m;
    }

    // Estrategia nueva definida fuera de Descuentos.cs: no se edita nada existente.
    private class MitadDePrecio : IDescuento
    {
        public decimal Aplicar(decimal importe) => importe / 2;
    }

    private static Carrito CarritoDe100(IDescuento descuento)
    {
        var carrito = new Carrito(descuento);
        carrito.Anadir(60m);
        carrito.Anadir(40m);
        return carrito;
    }

    public static void Ejecutar()
    {
        Comprobar.Igual(100m, CarritoDe100(new SinDescuento()).Total(), "sin descuento");
        Comprobar.Igual(90m, CarritoDe100(new Porcentaje(10m)).Total(), "porcentaje");

        var pequeno = new Carrito(new Fijo(50m));
        pequeno.Anadir(20m);
        Comprobar.Igual(0m, pequeno.Total(), "fijo no baja de cero");

        var carrito = CarritoDe100(new SinDescuento());
        carrito.CambiarDescuento(new Fijo(30m));
        Comprobar.Igual(70m, carrito.Total(), "cambio en ejecución");

        var conFalso = new Carrito(new Falso());
        conFalso.Anadir(10m);
        Comprobar.Igual(42m, conFalso.Total(), "estrategia falsa");

        Comprobar.Igual(50m, CarritoDe100(new MitadDePrecio()).Total(), "estrategia nueva");

        Console.WriteLine("OK descuentos");
    }
}
