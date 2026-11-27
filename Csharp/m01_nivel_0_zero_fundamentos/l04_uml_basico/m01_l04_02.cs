using System;

public class Animal
{
    public virtual string Hablar() => "...";
}

public class Perro : Animal // flecha de Perro hacia Animal
{
    public override string Hablar() => "Guau";
}

public class Programa
{
    public static void Main()
    {
        Console.WriteLine(new Perro().Hablar()); // Guau
    }
}
