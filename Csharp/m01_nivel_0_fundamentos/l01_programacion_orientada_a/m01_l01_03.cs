using System;

var g = new Gato("Misi");
Console.WriteLine(g.Presentarse());  // Soy Misi
Console.WriteLine(g.Maullar());      // Miau

class Animal
{
    public string Nombre { get; }
    public Animal(string nombre) { Nombre = nombre; }
    public string Presentarse() => $"Soy {Nombre}";
}

class Gato : Animal
{
    public Gato(string nombre) : base(nombre) { }
    public string Maullar() => "Miau";
}
