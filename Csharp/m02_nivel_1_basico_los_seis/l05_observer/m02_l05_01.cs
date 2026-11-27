using System;

class Pantalla
{
    public void Mostrar(double t) => Console.WriteLine($"Pantalla: {t} grados");
}

class Alarma
{
    public void Comprobar(double t)
    {
        if (t > 30) Console.WriteLine("Alarma: demasiado calor");
    }
}

class Estacion
{
    private readonly Pantalla _pantalla = new Pantalla(); // el emisor crea a los interesados
    private readonly Alarma _alarma = new Alarma();

    public void Medir(double t)
    {
        _pantalla.Mostrar(t);
        _alarma.Comprobar(t);
    }
}

class Programa
{
    static void Main()
    {
        new Estacion().Medir(35);
        // Pantalla: 35 grados
        // Alarma: demasiado calor
    }
}
