using System;

class BotonClaro { public string Dibujar() => "[Boton claro]"; }
class BotonOscuro { public string Dibujar() => "[Boton oscuro]"; }
class CasillaClara { public string Dibujar() => "[Casilla clara]"; }
class CasillaOscura { public string Dibujar() => "[Casilla oscura]"; }

class Program
{
    static string Pantalla(string tema)
    {
        if (tema == "claro")
            return new BotonClaro().Dibujar() + " " + new CasillaClara().Dibujar();
        return new BotonOscuro().Dibujar() + " " + new CasillaOscura().Dibujar();
    }

    static void Main()
    {
        Console.WriteLine(Pantalla("claro"));   // [Boton claro] [Casilla clara]
        Console.WriteLine(Pantalla("oscuro"));  // [Boton oscuro] [Casilla oscura]
    }
}
