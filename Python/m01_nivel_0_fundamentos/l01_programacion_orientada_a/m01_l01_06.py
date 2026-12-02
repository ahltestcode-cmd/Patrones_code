from abc import ABC, abstractmethod

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, importe):
        ...

class SinDescuento(Descuento):
    def aplicar(self, importe):
        return importe

class DiezPorCiento(Descuento):
    def aplicar(self, importe):
        return importe * 0.9

class Carrito:
    def __init__(self, descuento):
        self._precios = []          # encapsulado
        self._descuento = descuento

    def añadir(self, precio):
        self._precios.append(precio)

    def total(self):
        return self._descuento.aplicar(sum(self._precios))

c = Carrito(DiezPorCiento())
c.añadir(50)
c.añadir(50)
print(c.total())  # 90.0
print(Carrito(SinDescuento()).total())  # 0
