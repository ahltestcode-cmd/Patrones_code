using Pedidos;

if (args.Length > 0 && args[0] == "pruebas")
{
    PruebasLegacy.Ejecutar();
    PruebasNucleo.Ejecutar();
    PruebasAdaptadores.Ejecutar();
    Console.WriteLine($"Fallos: {Comprobador.Fallos}");
    return Comprobador.Fallos == 0 ? 0 : 1;
}

Console.WriteLine("Ejecuta: dotnet run -- pruebas");
return 0;
