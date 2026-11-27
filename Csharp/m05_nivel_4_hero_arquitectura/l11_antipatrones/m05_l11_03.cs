using System;

public static class Programa
{
    public static double Procesar(int cantidad, bool clienteVip, string cupon)
    {
        if (cantidad > 0)
        {
            double total;
            if (clienteVip)
            {
                if (cupon == "EXTRA") total = cantidad * 10 * 0.7;
                else total = cantidad * 10 * 0.9;
            }
            else
            {
                if (cupon == "EXTRA") total = cantidad * 10 * 0.8;
                else total = cantidad * 10;
            }
            return total;
        }
        else
        {
            return -1;
        }
    }

    public static void Main() => Console.WriteLine(Procesar(2, true, "EXTRA")); // 14
}
