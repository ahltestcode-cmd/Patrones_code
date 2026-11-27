using Pedidos;

if (args.Length > 0 && args[0] == "pruebas")
{
    PruebasLegacy.Ejecutar();
    PruebasNucleo.Ejecutar();
    PruebasAdaptadores.Ejecutar();
    PruebasEquivalencia.Ejecutar();
    Console.WriteLine($"Fallos: {Comprobador.Fallos}");
    return Comprobador.Fallos == 0 ? 0 : 1;
}

var ruta = "pedidos.txt";
if (File.Exists(ruta)) File.Delete(ruta);
var servicio = Composicion.Construir(ruta);
servicio.Crear("Ana", "vip", new List<Linea> { new Linea("lapiz", 2.5, 4) });
servicio.Crear("Luis", "empleado", new List<Linea> { new Linea("cuaderno", 3.2, 3), new Linea("goma", 0.5, 2) });
servicio.Crear("Eva", "normal", new List<Linea> { new Linea("regla", 1.99, 3) });
Console.WriteLine($"Total de pedidos: {servicio.Listar().Count}");
return 0;
