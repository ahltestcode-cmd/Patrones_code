namespace Tienda;

public static class Pruebas
{
    private static int _fallos;

    private static void Igual<T>(T esperado, T real, string nombre)
    {
        if (EqualityComparer<T>.Default.Equals(esperado, real))
        {
            Console.WriteLine($"ok     {nombre}");
        }
        else
        {
            Console.WriteLine($"FALLA  {nombre}: esperado {esperado}, real {real}");
            _fallos++;
        }
    }

    private static void Lanza(Action accion, string mensaje, string nombre)
    {
        try
        {
            accion();
            Console.WriteLine($"FALLA  {nombre}: no lanzó excepción");
            _fallos++;
        }
        catch (ArgumentException e) when (e.Message == mensaje)
        {
            Console.WriteLine($"ok     {nombre}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"FALLA  {nombre}: {e.Message}");
            _fallos++;
        }
    }

    private static void Caracterizacion()
    {
        var casos = new (string Cliente, double Importe, double Esperado)[]
        {
            ("vip", 50, 40.0),
            ("vip", 100, 80.0),
            ("vip", 200, 150.0),
            ("estandar", 100, 100.0),
            ("estandar", 200, 190.0),
            ("empleado", 100, 70.0),
        };
        foreach (var c in casos)
        {
            Registro.Reiniciar();
            Igual(c.Esperado, new GestorTienda().Procesar(c.Cliente, c.Importe), $"{c.Cliente} {c.Importe}");
        }
        Registro.Reiniciar();
        Lanza(() => new GestorTienda().Procesar("vip", 0), "importe invalido", "importe invalido");
        Lanza(() => new GestorTienda().Procesar("raro", 10), "cliente desconocido", "cliente desconocido");
        Lanza(() => new GestorTienda().Procesar("raro", -5), "importe invalido", "importe invalido tiene prioridad");
        Registro.Reiniciar();
        new GestorTienda().Procesar("vip", 200);
        var registro = Registro.Obtener();
        Igual(1, registro.Pedidos.Count, "un pedido guardado");
        Igual(150.0, registro.Pedidos[0].Total, "total guardado");
        Igual("Pedido de vip: 150.00", registro.Mensajes[0], "mensaje guardado");
    }

    private static void PruebasDescuentos()
    {
        Igual(0.20, new DescuentoVip().Descuento(100), "vip en 100");
        Igual(0.25, new DescuentoVip().Descuento(100.01), "vip en 100.01");
        Igual(0.0, new DescuentoEstandar().Descuento(199.99), "estandar en 199.99");
        Igual(0.05, new DescuentoEstandar().Descuento(200), "estandar en 200");
        Igual(0.30, new DescuentoEmpleado().Descuento(1), "empleado fijo");
    }

    public static int Ejecutar()
    {
        Caracterizacion();
        PruebasDescuentos();
        Console.WriteLine(_fallos == 0 ? "TODO OK" : $"{_fallos} fallos");
        return _fallos == 0 ? 0 : 1;
    }
}
