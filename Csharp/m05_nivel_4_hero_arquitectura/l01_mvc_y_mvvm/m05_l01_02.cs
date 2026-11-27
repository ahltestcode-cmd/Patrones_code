using System;
using System.Collections.Generic;

interface IObservadorContador
{
    void Actualizar(ModeloContador modelo);
}

class ModeloContador
{
    private const int Limite = 3;
    private int valor = 0;
    private readonly List<IObservadorContador> observadores = new();

    public int Valor => valor;

    public void Suscribir(IObservadorContador o) => observadores.Add(o);

    public void Incrementar()
    {
        if (valor >= Limite) return;
        valor++;
        foreach (var o in new List<IObservadorContador>(observadores))
            o.Actualizar(this);
    }
}

class VistaConsola : IObservadorContador
{
    public void Actualizar(ModeloContador modelo) =>
        Console.WriteLine($"Valor: {modelo.Valor}");
}

class ControladorContador
{
    private readonly ModeloContador modelo;

    public ControladorContador(ModeloContador modelo) => this.modelo = modelo;

    public void AlPulsarMas() => modelo.Incrementar();
}

class Programa
{
    static void Main()
    {
        var modelo = new ModeloContador();
        modelo.Suscribir(new VistaConsola());
        var controlador = new ControladorContador(modelo);
        for (int i = 0; i < 5; i++) controlador.AlPulsarMas();
        // Valor: 1 / Valor: 2 / Valor: 3
    }
}
