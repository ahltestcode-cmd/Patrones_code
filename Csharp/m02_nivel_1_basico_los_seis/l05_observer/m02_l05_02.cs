using System;
using System.Collections.Generic;

interface IObservador
{
    void Actualizar(double temperatura);
}

class Estacion
{
    private readonly List<IObservador> _observadores = new List<IObservador>();

    public void Suscribir(IObservador obs)
    {
        if (!_observadores.Contains(obs)) _observadores.Add(obs);
    }

    public void Cancelar(IObservador obs) => _observadores.Remove(obs);

    public void Medir(double temperatura) => Notificar(temperatura);

    private void Notificar(double temperatura)
    {
        foreach (var obs in new List<IObservador>(_observadores)) // copia
            obs.Actualizar(temperatura);
    }
}

class Pantalla : IObservador
{
    public void Actualizar(double temperatura) =>
        Console.WriteLine($"Pantalla: {temperatura} grados");
}

class Alarma : IObservador
{
    public void Actualizar(double temperatura)
    {
        if (temperatura > 30) Console.WriteLine("Alarma: demasiado calor");
    }
}

class Programa
{
    static void Main()
    {
        var estacion = new Estacion();
        var pantalla = new Pantalla();
        estacion.Suscribir(pantalla);
        estacion.Suscribir(new Alarma());

        estacion.Medir(35);
        // Pantalla: 35 grados
        // Alarma: demasiado calor

        estacion.Cancelar(pantalla);
        estacion.Medir(20);
        // (no se imprime nada)
    }
}
