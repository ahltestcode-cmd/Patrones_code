using System;
using System.Collections.Generic;

class ArbolPesado
{
    public int X, Y;
    public string Tipo;
    public string Textura; // cada árbol guarda su dato

    public ArbolPesado(int x, int y, string tipo, string textura)
    {
        X = x; Y = y; Tipo = tipo; Textura = textura;
    }
}

class Programa
{
    static void Main()
    {
        var arboles = new List<ArbolPesado>();
        for (int i = 0; i < 3; i++)
            arboles.Add(new ArbolPesado(i, i, "pino", new string('p', 5000)));
        Console.WriteLine(arboles.Count); // 3
    }
}
