// Añade estas clases al programa anterior
class BotonContraste : IBoton { public string Dibujar() => "[BOTON CONTRASTE]"; }
class CasillaContraste : ICasilla { public string Dibujar() => "[CASILLA CONTRASTE]"; }
class FabricaContraste : IFabricaUI
{
    public IBoton CrearBoton() => new BotonContraste();
    public ICasilla CrearCasilla() => new CasillaContraste();
}

// En Main:
// Console.WriteLine(new Aplicacion(new FabricaContraste()).Pintar());
// Salida: [BOTON CONTRASTE] [CASILLA CONTRASTE]
