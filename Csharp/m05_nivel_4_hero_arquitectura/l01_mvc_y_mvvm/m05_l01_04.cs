using System;
using System.Collections.Generic;

class Contador
{
    public int Valor { get; private set; }

    public void Incrementar()
    {
        if (Valor < 3) Valor++;
    }
}

class VistaModeloContador
{
    private readonly Contador modelo;
    private readonly List<Action> suscriptores = new();

    public VistaModeloContador(Contador modelo) => this.modelo = modelo;

    public string Texto => $"Valor: {modelo.Valor}";

    public void Enlazar(Action accion) => suscriptores.Add(accion);

    public void Incrementar()
    {
        modelo.Incrementar();
        foreach (var a in new List<Action>(suscriptores)) a();
    }
}

class Programa
{
    static void Main()
    {
        var vm = new VistaModeloContador(new Contador());
        vm.Enlazar(() => Console.WriteLine(vm.Texto));
        vm.Incrementar(); // Valor: 1
        vm.Incrementar(); // Valor: 2
    }
}
