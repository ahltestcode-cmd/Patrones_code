using System;
using System.Linq;

class Program
{
    static void Comprobar(bool condicion, string mensaje)
    {
        if (!condicion) throw new Exception("Fallo: " + mensaje);
    }

    static void Main()
    {
        var repo = new RepositorioMemoria();
        var comandos = new ManejadorComandos(repo);
        var consultas = new ManejadorConsultas(repo);

        // Escritura: efecto en el estado
        comandos.Crear(new CrearProducto(1, "lapiz", 1.5));
        Comprobar(repo.Obtener(1)!.Precio == 1.5, "precio inicial");

        // Escritura: regla de negocio
        try
        {
            comandos.Crear(new CrearProducto(2, "goma", -1));
            Comprobar(false, "debia fallar");
        }
        catch (ArgumentException) { }
        Comprobar(repo.Obtener(2) == null, "no se guardo");

        // Lectura: no cambia el estado
        int antes = repo.Listar().Count;
        consultas.Listar(new ListarProductos());
        Comprobar(repo.Listar().Count == antes, "la consulta no cambia nada");

        // Lectura: filtro
        comandos.Crear(new CrearProducto(3, "mochila", 30.0));
        var baratos = consultas.Listar(new ListarProductos(10));
        Comprobar(baratos.Count == 1 && baratos[0].Nombre == "lapiz", "filtro");
        Console.WriteLine("Todas las pruebas pasan"); // Todas las pruebas pasan
    }
}
