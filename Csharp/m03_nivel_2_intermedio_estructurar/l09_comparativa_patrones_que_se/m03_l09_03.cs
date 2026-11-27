using System;

class SensorFahrenheit // clase ajena
{
    public double LeerF() => 212.0;
}

class Adaptador // Adapter: cumple el contrato que el cliente espera
{
    private readonly SensorFahrenheit _sensor;

    public Adaptador(SensorFahrenheit sensor) { _sensor = sensor; }

    public double Celsius() => (_sensor.LeerF() - 32) * 5 / 9; // contrato esperado
}

class Audio
{
    public void Activar() => Console.WriteLine("Audio listo");
}

class Pantalla
{
    public void Activar() => Console.WriteLine("Pantalla lista");
}

class Cine // Facade: interfaz nueva que simplifica varias clases
{
    private readonly Audio _audio;
    private readonly Pantalla _pantalla;

    public Cine(Audio audio, Pantalla pantalla)
    {
        _audio = audio;
        _pantalla = pantalla;
    }

    public void VerPelicula()
    {
        _audio.Activar();
        _pantalla.Activar();
    }
}

class Programa
{
    static void Main()
    {
        Console.WriteLine(new Adaptador(new SensorFahrenheit()).Celsius()); // 100
        new Cine(new Audio(), new Pantalla()).VerPelicula();
        // Audio listo
        // Pantalla lista
    }
}
