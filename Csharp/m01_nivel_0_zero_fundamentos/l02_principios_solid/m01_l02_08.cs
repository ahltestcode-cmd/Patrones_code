using System;

interface ITrabaja { string Trabajar(); }
interface ICome { string Comer(); }

class Robot : ITrabaja
{
    public string Trabajar() => "trabajando";
}

class Persona : ITrabaja, ICome
{
    public string Trabajar() => "trabajando";
    public string Comer() => "comiendo";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(new Robot().Trabajar());   // trabajando
        Console.WriteLine(new Persona().Comer());    // comiendo
    }
}
