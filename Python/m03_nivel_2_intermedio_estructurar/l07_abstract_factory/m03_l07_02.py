from abc import ABC, abstractmethod

# Productos abstractos
class Boton(ABC):
    @abstractmethod
    def dibujar(self) -> str: ...

class Casilla(ABC):
    @abstractmethod
    def dibujar(self) -> str: ...

# Fábrica abstracta
class FabricaUI(ABC):
    @abstractmethod
    def crear_boton(self) -> Boton: ...

    @abstractmethod
    def crear_casilla(self) -> Casilla: ...

# Familia clara
class BotonClaro(Boton):
    def dibujar(self):
        return "[Boton claro]"

class CasillaClara(Casilla):
    def dibujar(self):
        return "[Casilla clara]"

class FabricaClara(FabricaUI):
    def crear_boton(self):
        return BotonClaro()

    def crear_casilla(self):
        return CasillaClara()

# Familia oscura
class BotonOscuro(Boton):
    def dibujar(self):
        return "[Boton oscuro]"

class CasillaOscura(Casilla):
    def dibujar(self):
        return "[Casilla oscura]"

class FabricaOscura(FabricaUI):
    def crear_boton(self):
        return BotonOscuro()

    def crear_casilla(self):
        return CasillaOscura()

# Cliente: solo conoce interfaces
class Aplicacion:
    def __init__(self, fabrica: FabricaUI):
        self._boton = fabrica.crear_boton()
        self._casilla = fabrica.crear_casilla()

    def pintar(self) -> str:
        return self._boton.dibujar() + " " + self._casilla.dibujar()

if __name__ == "__main__":
    print(Aplicacion(FabricaClara()).pintar())   # [Boton claro] [Casilla clara]
    print(Aplicacion(FabricaOscura()).pintar())  # [Boton oscuro] [Casilla oscura]
