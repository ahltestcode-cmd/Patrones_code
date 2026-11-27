using System.Globalization;
using Tienda;

if (args.Length > 0 && args[0] == "pruebas")
{
    return Pruebas.Ejecutar();
}

var repositorio = new RepositorioMemoria();
var notificador = new NotificadorMemoria();
var servicio = new ServicioPedidos(Politicas.PorDefecto(), repositorio, notificador);

foreach (var (cliente, importe) in new[] { ("vip", 200.0), ("estandar", 50.0), ("empleado", 100.0) })
{
    var total = servicio.Procesar(cliente, importe);
    Console.WriteLine($"{cliente} {importe} -> {total.ToString("F2", CultureInfo.InvariantCulture)}");
}
Console.WriteLine($"Pedidos guardados: {repositorio.Listar().Count}");
Console.WriteLine(notificador.Mensajes[^1]);
return 0;
