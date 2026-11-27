using System;
using System.Collections.Generic;

public class Enemigo
{
    public string Nombre;
    public int Vida;
    public List<string> Objetos = new List<string>();

    public Enemigo Clonar()
    {
        var copia = (Enemigo)MemberwiseClone();
        copia.Objetos = new List<string>(Objetos);
        return copia;
    }
}

public class RegistroPrototipos
{
    private readonly Dictionary<string, Enemigo> _prototipos = new Dictionary<string, Enemigo>();

    public void Registrar(string clave, Enemigo prototipo)
    {
        _prototipos[clave] = prototipo;
    }

    public Enemigo Crear(string clave)
    {
        return _prototipos[clave].Clonar();
    }
}

public class Programa
{
    public static void Main()
    {
        var registro = new RegistroPrototipos();
        var orco = new Enemigo { Nombre = "Orco", Vida = 100 };
        orco.Objetos.Add("espada");
        registro.Registrar("orco", orco);

        var a = registro.Crear("orco");
        var b = registro.Crear("orco");
        b.Objetos.Add("casco");

        Console.WriteLine(string.Join(", ", a.Objetos)); // espada
        Console.WriteLine(string.Join(", ", b.Objetos)); // espada, casco
    }
}
