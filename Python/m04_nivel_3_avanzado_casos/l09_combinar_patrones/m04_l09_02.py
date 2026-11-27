class VisitanteForma(ABC):
    @abstractmethod
    def visitar_circulo(self, c): ...
    @abstractmethod
    def visitar_rectangulo(self, r): ...

class CirculoV(Circulo):
    def aceptar(self, v):
        return v.visitar_circulo(self)

class RectanguloV(Rectangulo):
    def aceptar(self, v):
        return v.visitar_rectangulo(self)

class CalculaArea(VisitanteForma):
    def visitar_circulo(self, c):
        return round(3.14159 * c.r ** 2, 2)
    def visitar_rectangulo(self, r):
        return r.ancho * r.alto

class Lienzo:
    def __init__(self):
        self._formas = []  # detalle oculto
    def agregar(self, forma):
        self._formas.append(forma)
    def __iter__(self):  # Iterator integrado
        return iter(self._formas)

lienzo = Lienzo()
render = RenderTexto()
lienzo.agregar(CirculoV(0, 0, 2, render))
lienzo.agregar(RectanguloV(1, 1, 3, 4, render))

area = CalculaArea()
for forma in lienzo:
    print(forma.dibujar(), forma.aceptar(area))
# circulo(0,0,r=2) 12.57
# rect(1,1,3x4) 12
