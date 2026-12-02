using System;

public class Impresora
{
    public void Imprimir(string texto) =>
        Console.WriteLine("Imprimiendo: " + texto);
}

public class Informe
{
    public void Enviar(Impresora impresora) // dependencia: solo parámetro
    {
        impresora.Imprimir("Informe mensual");
    }
}

public class Programa
{
    public static void Main()
    {
        new Informe().Enviar(new Impresora()); // Imprimiendo: Informe mensual
    }
}
