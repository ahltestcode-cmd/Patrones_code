import copy
from abc import ABC, abstractmethod

class Renderizador(ABC):
    @abstractmethod
    def circulo(self, x, y, r): ...
    @abstractmethod
    def rectangulo(self, x, y, ancho, alto): ...

class RenderTexto(Renderizador):
    def circulo(self, x, y, r):
        return f"circulo({x},{y},r={r})"
    def rectangulo(self, x, y, ancho, alto):
        return f"rect({x},{y},{ancho}x{alto})"

class Forma(ABC):
    def __init__(self, x, y, renderizador):
        self.x = x
        self.y = y
        self.renderizador = renderizador  # el puente

    def clonar(self):
        # Copia superficial: el renderizador se comparte a propósito
        return copy.copy(self)

    @abstractmethod
    def dibujar(self): ...

class Circulo(Forma):
    def __init__(self, x, y, r, renderizador):
        super().__init__(x, y, renderizador)
        self.r = r
    def dibujar(self):
        return self.renderizador.circulo(self.x, self.y, self.r)

class Rectangulo(Forma):
    def __init__(self, x, y, ancho, alto, renderizador):
        super().__init__(x, y, renderizador)
        self.ancho = ancho
        self.alto = alto
    def dibujar(self):
        return self.renderizador.rectangulo(self.x, self.y, self.ancho, self.alto)

c = Circulo(0, 0, 5, RenderTexto())
copia = c.clonar()
copia.x = 10
print(c.dibujar())      # circulo(0,0,r=5)
print(copia.dibujar())  # circulo(10,0,r=5)
print(copia is c)       # False
