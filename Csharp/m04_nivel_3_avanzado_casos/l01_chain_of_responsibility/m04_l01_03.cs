using System;
using System.Collections.Generic;

class Validador
{
    private Validador? _siguiente;

    public Validador Enlazar(Validador siguiente)
    {
        _siguiente = siguiente;
        return siguiente;
    }

    public string Validar(Dictionary<string, object> pedido)
    {
        string? error = Comprobar(pedido);
        if (error is not null) return error;   // corta la cadena
        if (_siguiente is not null) return _siguiente.Validar(pedido);
        return "OK";                           // fin sin errores
    }

    protected virtual string? Comprobar(Dictionary<string, object> pedido) => null;
}

class ClienteInformado : Validador
{
    protected override string? Comprobar(Dictionary<string, object> pedido) =>
        string.IsNullOrEmpty((string)pedido["cliente"]) ? "Falta el cliente" : null;
}

class ImportePositivo : Validador
{
    protected override string? Comprobar(Dictionary<string, object> pedido) =>
        (int)pedido["importe"] <= 0 ? "El importe debe ser positivo" : null;
}

class HayStock : Validador
{
    protected override string? Comprobar(Dictionary<string, object> pedido) =>
        (int)pedido["cantidad"] > 10 ? "No hay stock suficiente" : null;
}

class Programa
{
    static Dictionary<string, object> Pedido(string cliente, int importe, int cantidad) =>
        new() { ["cliente"] = cliente, ["importe"] = importe, ["cantidad"] = cantidad };

    static void Main()
    {
        var cadena = new ClienteInformado();
        cadena.Enlazar(new ImportePositivo()).Enlazar(new HayStock());

        Console.WriteLine(cadena.Validar(Pedido("Ana", 50, 2)));  // OK
        Console.WriteLine(cadena.Validar(Pedido("", 50, 2)));     // Falta el cliente
        Console.WriteLine(cadena.Validar(Pedido("Ana", 0, 2)));   // El importe debe ser positivo
        Console.WriteLine(cadena.Validar(Pedido("Ana", 50, 99))); // No hay stock suficiente
    }
}
