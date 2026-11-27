# Continúa el código anterior
class BotonContraste(Boton):
    def dibujar(self):
        return "[BOTON CONTRASTE]"

class CasillaContraste(Casilla):
    def dibujar(self):
        return "[CASILLA CONTRASTE]"

class FabricaContraste(FabricaUI):
    def crear_boton(self):
        return BotonContraste()

    def crear_casilla(self):
        return CasillaContraste()

print(Aplicacion(FabricaContraste()).pintar())  # [BOTON CONTRASTE] [CASILLA CONTRASTE]
