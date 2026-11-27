using System;
using System.Diagnostics;

class Pruebas
{
    static void Main()
    {
        // Reutiliza Editor e Historial de las secciones anteriores
        var editor = new Editor();
        editor.Escribir("abc");
        IMemento punto = editor.Guardar();
        editor.Escribir("def");
        editor.Restaurar(punto);
        Comprobar(editor.ToString() == "'abc' (cursor 3)");

        // El memento no cambia aunque el editor siga cambiando
        editor.Escribir("xyz");
        editor.Restaurar(punto);
        Comprobar(editor.ToString() == "'abc' (cursor 3)");

        // Deshacer con historial vacío no falla
        new Historial(new Editor()).Deshacer();
        Console.WriteLine("Pruebas OK"); // Pruebas OK
    }

    static void Comprobar(bool condicion)
    {
        if (!condicion) throw new Exception("Prueba fallida");
    }
}
