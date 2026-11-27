// Reutiliza las clases de la sección anterior
using System;
using System.Collections.Generic;
using System.Diagnostics;

class MediadorEspia : IMediador
{
    public List<string> Avisos { get; } = new List<string>();
    public void Notificar(object emisor, string evento) => Avisos.Add(evento);
}

class Pruebas
{
    static void Main()
    {
        var espia = new MediadorEspia();
        var casilla = new Casilla(espia);
        casilla.Marcar(true);
        Debug.Assert(espia.Avisos.Count == 1 && espia.Avisos[0] == "cambio");

        var form = new MediadorFormulario();
        var casos = new (bool, string, bool)[]
        {
            (false, "", false),
            (true, "", false),
            (false, "a@b.c", false),
            (true, "a@b.c", true),
        };
        foreach (var (marcada, texto, esperado) in casos)
        {
            form.Casilla.Marcar(marcada);
            form.Correo.Escribir(texto);
            if (form.Boton.Activo != esperado) throw new Exception("Fallo");
        }
        Console.WriteLine("OK"); // OK
    }
}
