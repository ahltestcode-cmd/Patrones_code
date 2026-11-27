# Continúa el código anterior
class BotonFalso(Boton):
    def dibujar(self):
        return "B"

class CasillaFalsa(Casilla):
    def dibujar(self):
        return "C"

class FabricaFalsa(FabricaUI):
    def crear_boton(self):
        return BotonFalso()

    def crear_casilla(self):
        return CasillaFalsa()

assert Aplicacion(FabricaFalsa()).pintar() == "B C"

# Coherencia de familia: ambos productos son de la misma familia
app = Aplicacion(FabricaOscura())
assert "oscuro" in app.pintar() and "oscura" in app.pintar()
print("Pruebas correctas")  # Pruebas correctas
