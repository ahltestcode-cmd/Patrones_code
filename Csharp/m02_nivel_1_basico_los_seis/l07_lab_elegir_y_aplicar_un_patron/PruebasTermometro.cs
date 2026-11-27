namespace Lab;

public static class PruebasTermometro
{
    private static double CelsiusDe(double fahrenheit)
    {
        ITermometro termometro = new AdaptadorSensorLegado(new SensorLegado(fahrenheit));
        return termometro.GradosCelsius();
    }

    private static void Aproximado(double esperado, double real, string nombre)
    {
        Comprobar.Cierto(Math.Abs(esperado - real) < 1e-9, nombre);
    }

    public static void Ejecutar()
    {
        Aproximado(100, CelsiusDe(212), "ebullición");
        Aproximado(0, CelsiusDe(32), "congelación");
        Aproximado(-40, CelsiusDe(-40), "escalas coinciden");
        Console.WriteLine("OK termometro");
    }
}
