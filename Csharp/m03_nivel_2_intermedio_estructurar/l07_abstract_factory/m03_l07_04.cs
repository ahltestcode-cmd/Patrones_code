// Añade estas clases al programa anterior
class BotonFalso : IBoton { public string Dibujar() => "B"; }
class CasillaFalsa : ICasilla { public string Dibujar() => "C"; }
class FabricaFalsa : IFabricaUI
{
    public IBoton CrearBoton() => new BotonFalso();
    public ICasilla CrearCasilla() => new CasillaFalsa();
}

// En Main:
// if (new Aplicacion(new FabricaFalsa()).Pintar() != "B C")
//     throw new Exception("Fallo");
// Console.WriteLine("Pruebas correctas");  // Pruebas correctas
