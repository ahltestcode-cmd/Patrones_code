from abc import ABC, abstractmethod

class Descuento(ABC):                # rol: Strategy
    @abstractmethod
    def aplicar(self, importe): ...

class SinDescuento(Descuento):       # rol: ConcreteStrategy
    def aplicar(self, importe):
        return importe

class DescuentoVip(Descuento):       # rol: ConcreteStrategy
    def aplicar(self, importe):
        return importe * 0.9

class Contexto:                      # rol: Context
    def __init__(self, descuento):
        self._descuento = descuento

    def calcular(self, importe):
        return self._descuento.aplicar(importe)

print(Contexto(DescuentoVip()).calcular(100))  # 90.0
print(Contexto(SinDescuento()).calcular(100))  # 100
