using System;
using System.Linq;

class RepositorioVentas
{
    public int[] Obtener() => new[] { 100, 250, 50 };
}

class CalculadoraTotal
{
    public int Total(int[] ventas) => ventas.Sum();
}

class Informe
{
    private readonly RepositorioVentas _repositorio;
    private readonly CalculadoraTotal _calculadora;
    private readonly Action<string> _salida;

    public Informe(RepositorioVentas repositorio, CalculadoraTotal calculadora,
                   Action<string> salida)
    {
        _repositorio = repositorio;
        _calculadora = calculadora;
        _salida = salida;
    }

    public void Generar() =>
        _salida($"Total: {_calculadora.Total(_repositorio.Obtener())}");
}

class Program
{
    static void Main() =>
        new Informe(new RepositorioVentas(), new CalculadoraTotal(), Console.WriteLine)
            .Generar(); // Total: 400
}
