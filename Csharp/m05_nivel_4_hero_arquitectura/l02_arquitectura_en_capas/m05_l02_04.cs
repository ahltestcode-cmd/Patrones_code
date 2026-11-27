using System;
using System.Collections.Generic;

interface IRepositorio
{
    void Guardar(string titulo);
}

class RepositorioFalso : IRepositorio
{
    public List<string> Guardados = new List<string>();

    public void Guardar(string titulo) => Guardados.Add(titulo);
}

class ServicioTareas
{
    private readonly IRepositorio _repositorio;

    public ServicioTareas(IRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public void Añadir(string titulo)
    {
        string limpio = titulo.Trim();
        if (limpio.Length == 0)
            throw new ArgumentException("El título no puede estar vacío");
        _repositorio.Guardar(limpio);
    }
}

class Programa
{
    static void Main()
    {
        var falso = new RepositorioFalso();
        var servicio = new ServicioTareas(falso);

        servicio.Añadir("  Pagar  ");
        if (falso.Guardados.Count != 1 || falso.Guardados[0] != "Pagar")
            throw new Exception("No se limpió el título");

        try
        {
            servicio.Añadir("  ");
            throw new Exception("Debió fallar");
        }
        catch (ArgumentException) { }

        if (falso.Guardados.Count != 1)
            throw new Exception("Se guardó algo inválido");
        Console.WriteLine("Pruebas OK"); // Pruebas OK
    }
}
