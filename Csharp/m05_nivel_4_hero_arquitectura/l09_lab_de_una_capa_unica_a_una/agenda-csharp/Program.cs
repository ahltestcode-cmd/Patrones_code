static void Presentar(ServicioAgenda servicio)
{
    Console.Write("Nombre: ");
    var nombre = Console.ReadLine() ?? "";
    Console.Write("Correo: ");
    var correo = Console.ReadLine() ?? "";
    try
    {
        servicio.Agregar(nombre, correo);
    }
    catch (ErrorAgenda error)
    {
        Console.WriteLine($"Error: {error.Message}");
    }
    foreach (var c in servicio.Listar())
        Console.WriteLine($"{c.Nombre} <{c.Correo}>");
}

static IRepositorioContactos CrearRepositorio(string[] argumentos)
{
    if (argumentos.Length >= 2 && argumentos[0] == "--archivo")
        return new RepositorioArchivo(argumentos[1]);
    return new RepositorioMemoria();
}

if (args.Contains("--probar"))
{
    Pruebas.Ejecutar();
    return;
}

var servicio = new ServicioAgenda(CrearRepositorio(args));
Presentar(servicio);
