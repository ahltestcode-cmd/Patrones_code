class BotonClaro:
    def dibujar(self):
        return "[Boton claro]"

class BotonOscuro:
    def dibujar(self):
        return "[Boton oscuro]"

class CasillaClara:
    def dibujar(self):
        return "[Casilla clara]"

class CasillaOscura:
    def dibujar(self):
        return "[Casilla oscura]"

def pantalla(tema):
    if tema == "claro":
        boton = BotonClaro()
        casilla = CasillaClara()
    else:
        boton = BotonOscuro()
        casilla = CasillaOscura()
    return boton.dibujar() + " " + casilla.dibujar()

print(pantalla("claro"))   # [Boton claro] [Casilla clara]
print(pantalla("oscuro"))  # [Boton oscuro] [Casilla oscura]
