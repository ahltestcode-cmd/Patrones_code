using System;
using System.Collections.Generic;
using System.Diagnostics;

class Espia : Validador
{
    private readonly List<string> _registro;
    public Espia(List<string> registro) { _registro = registro; }

    protected override string? Comprobar(Dictionary<string, object> pedido)
    {
        _registro.Add("espia");
        return null;
    }
}

class Pruebas
{
    static Dictionary<string, object> Pedido(int importe) =>
        new() { ["importe"] = importe };

    static void Main()
    {
        // Un manejador aislado:
        Debug.Assert(new ImportePositivo().Validar(Pedido(0)) == "El importe debe ser positivo");
        Debug.Assert(new ImportePositivo().Validar(Pedido(5)) == "OK");

        // Si un eslabón corta, los siguientes NO se ejecutan:
        var registro = new List<string>();
        var cadena = new ImportePositivo();
        cadena.Enlazar(new Espia(registro));
        cadena.Validar(Pedido(0));
        Debug.Assert(registro.Count == 0);

        // Si todo pasa, el espía sí recibe la petición:
        cadena.Validar(Pedido(5));
        Debug.Assert(registro.Count == 1);
        Console.WriteLine("Pruebas superadas"); // Pruebas superadas
    }
}
