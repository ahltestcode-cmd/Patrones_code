from abc import ABC, abstractmethod

class Renderizador(ABC):
    @abstractmethod
    def renderizar(self, nombre):
        pass

class RenderTexto(Renderizador):
    def renderizar(self, nombre):
        return f"[texto] {nombre}"

class RenderVectorial(Renderizador):
    def renderizar(self, nombre):
        return f"<svg>{nombre}</svg>"

class Figura(ABC):
    def __init__(self, renderizador):
        self._renderizador = renderizador  # el puente

    @abstractmethod
    def dibujar(self):
        pass

class Circulo(Figura):
    def dibujar(self):
        return self._renderizador.renderizar("circulo")

class Cuadrado(Figura):
    def dibujar(self):
        return self._renderizador.renderizar("cuadrado")

for figura in (Circulo(RenderTexto()), Cuadrado(RenderTexto()),
               Circulo(RenderVectorial()), Cuadrado(RenderVectorial())):
    print(figura.dibujar())
# [texto] circulo
# [texto] cuadrado
# <svg>circulo</svg>
# <svg>cuadrado</svg>
