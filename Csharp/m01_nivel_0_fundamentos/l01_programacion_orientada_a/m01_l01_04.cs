using System;
using System.Collections.Generic;

var animales = new List<Animal> { new Perro(), new Gato(), new Animal() };
foreach (var a in animales)
    Console.WriteLine(a.Sonido());  // Guau, Miau, ...

class Animal
{
    public virtual string Sonido() => "...";
}

class Perro : Animal
{
    public override string Sonido() => "Guau";
}

class Gato : Animal
{
    public override string Sonido() => "Miau";
}
