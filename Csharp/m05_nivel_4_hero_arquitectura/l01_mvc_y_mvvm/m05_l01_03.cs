using System;
using System.Collections.Generic;

class Espia : IObservadorContador
{
    public List<int> Recibidos = new();

    public void Actualizar(ModeloContador modelo) => Recibidos.Add(modelo.Valor);
}

class Pruebas
{
    static void Main()
    {
        var modelo = new ModeloContador(); // el de la sección anterior
        var espia = new Espia();
        modelo.Suscribir(espia);
        for (int i = 0; i < 5; i++) modelo.Incrementar();

        if (espia.Recibidos.Count != 3 || modelo.Valor != 3)
            throw new Exception("Fallo");
        Console.WriteLine("OK"); // OK
    }
}
