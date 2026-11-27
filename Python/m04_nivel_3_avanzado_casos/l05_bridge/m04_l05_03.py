from abc import ABC, abstractmethod

class Renderizador(ABC):
    @abstractmethod
    def renderizar(self, nombre):
        pass

class Figura(ABC):
    def __init__(self, renderizador):
        self._renderizador = renderizador

class Circulo(Figura):
    def dibujar(self):
        return self._renderizador.renderizar("circulo")

class RenderEspia(Renderizador):
    def __init__(self):
        self.recibidos = []

    def renderizar(self, nombre):
        self.recibidos.append(nombre)
        return "ok"

espia = RenderEspia()
resultado = Circulo(espia).dibujar()
assert resultado == "ok"
assert espia.recibidos == ["circulo"]
print("Prueba superada")  # Prueba superada
