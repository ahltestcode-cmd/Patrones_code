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

IRepositorioContactos repositorio = new RepositorioMemoria();
var servicio = new ServicioAgenda(repositorio);
Presentar(servicio);
Presentar(servicio);
