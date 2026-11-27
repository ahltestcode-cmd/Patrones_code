using System;

class Contador
{
    private int valor = 0;

    public void Incrementar()
    {
        if (valor < 3) valor++;
        Console.WriteLine($"Valor: {valor}"); // mezcla regla y presentación
    }
}

class Programa
{
    static void Main()
    {
        var c = new Contador();
        for (int i = 0; i < 5; i++) c.Incrementar();
        // Valor: 1 / Valor: 2 / Valor: 3 / Valor: 3 / Valor: 3
    }
}
