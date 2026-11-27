using System;

class OperacionSuma
{
    public int Ejecutar(int a, int b) => a + b;
}

class Programa
{
    static void Main()
    {
        // Sobrediseño: una clase entera para sumar dos números
        Console.WriteLine(new OperacionSuma().Ejecutar(2, 3)); // 5

        // Suficiente y claro:
        Console.WriteLine(2 + 3);                              // 5
    }
}
