namespace Lab;

public static class Program
{
    public static int Main()
    {
        try
        {
            PruebasDescuentos.Ejecutar();
            PruebasTermometro.Ejecutar();
            PruebasAvisos.Ejecutar();
            PruebasCorreo.Ejecutar();
            Console.WriteLine("Todas las pruebas pasan");
            return 0;
        }
        catch (Exception e)
        {
            Console.WriteLine($"FALLO: {e.Message}");
            return 1;
        }
    }
}
