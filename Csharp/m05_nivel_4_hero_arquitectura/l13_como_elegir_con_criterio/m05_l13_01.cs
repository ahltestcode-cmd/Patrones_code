using System;

public static class Envio
{
    public static double Coste(double peso, bool express)
    {
        if (express) return 10 + peso * 2;
        return 5 + peso;
    }
}

public class Programa
{
    public static void Main()
    {
        Console.WriteLine(Envio.Coste(3, false)); // 8
        Console.WriteLine(Envio.Coste(3, true));  // 16
    }
}
