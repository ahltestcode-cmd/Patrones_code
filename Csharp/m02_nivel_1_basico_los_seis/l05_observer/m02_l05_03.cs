using System;
using System.Collections.Generic;
using System.Linq;

class Espia : IObservador
{
    public List<double> Recibidos { get; } = new List<double>();
    public void Actualizar(double temperatura) => Recibidos.Add(temperatura);
}

class Prueba
{
    static void Main()
    {
        var estacion = new Estacion();
        var a = new Espia();
        var b = new Espia();
        estacion.Suscribir(a);
        estacion.Suscribir(b);

        estacion.Medir(10);
        estacion.Medir(25);
        Check(a.Recibidos.SequenceEqual(new[] { 10.0, 25.0 }));
        Check(b.Recibidos.SequenceEqual(new[] { 10.0, 25.0 }));

        estacion.Cancelar(b);
        estacion.Medir(40);
        Check(a.Recibidos.SequenceEqual(new[] { 10.0, 25.0, 40.0 }));
        Check(b.Recibidos.SequenceEqual(new[] { 10.0, 25.0 }));
        Console.WriteLine("OK"); // OK
    }

    static void Check(bool condicion)
    {
        if (!condicion) throw new Exception("Fallo");
    }
}
