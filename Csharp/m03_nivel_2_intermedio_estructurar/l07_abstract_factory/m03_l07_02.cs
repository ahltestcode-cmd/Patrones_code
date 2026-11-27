using System;

// Productos abstractos
interface IBoton { string Dibujar(); }
interface ICasilla { string Dibujar(); }

// Fábrica abstracta
interface IFabricaUI
{
    IBoton CrearBoton();
    ICasilla CrearCasilla();
}

// Familia clara
class BotonClaro : IBoton { public string Dibujar() => "[Boton claro]"; }
class CasillaClara : ICasilla { public string Dibujar() => "[Casilla clara]"; }
class FabricaClara : IFabricaUI
{
    public IBoton CrearBoton() => new BotonClaro();
    public ICasilla CrearCasilla() => new CasillaClara();
}

// Familia oscura
class BotonOscuro : IBoton { public string Dibujar() => "[Boton oscuro]"; }
class CasillaOscura : ICasilla { public string Dibujar() => "[Casilla oscura]"; }
class FabricaOscura : IFabricaUI
{
    public IBoton CrearBoton() => new BotonOscuro();
    public ICasilla CrearCasilla() => new CasillaOscura();
}

// Cliente: solo conoce interfaces
class Aplicacion
{
    private readonly IBoton _boton;
    private readonly ICasilla _casilla;

    public Aplicacion(IFabricaUI fabrica)
    {
        _boton = fabrica.CrearBoton();
        _casilla = fabrica.CrearCasilla();
    }

    public string Pintar() => _boton.Dibujar() + " " + _casilla.Dibujar();
}

class Program
{
    static void Main()
    {
        Console.WriteLine(new Aplicacion(new FabricaClara()).Pintar());   // [Boton claro] [Casilla clara]
        Console.WriteLine(new Aplicacion(new FabricaOscura()).Pintar());  // [Boton oscuro] [Casilla oscura]
    }
}
