using System;

class Programa
{
    static string Atender(int gravedad)
    {
        if (gravedad <= 1) return "Nivel 1: resuelto por el chatbot";
        else if (gravedad <= 3) return "Nivel 2: resuelto por un técnico";
        else if (gravedad <= 5) return "Nivel 3: resuelto por un ingeniero";
        else return "Sin manejador: escalar a dirección";
    }

    static void Main()
    {
        Console.WriteLine(Atender(2)); // Nivel 2: resuelto por un técnico
        Console.WriteLine(Atender(9)); // Sin manejador: escalar a dirección
    }
}
