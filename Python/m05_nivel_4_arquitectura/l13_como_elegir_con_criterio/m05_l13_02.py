from abc import ABC, abstractmethod

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, total):
        ...

class SinDescuento(Descuento):
    def aplicar(self, total):
        return total

class Vip(Descuento):
    def aplicar(self, total):
        return total * 0.8

class Pedido:
    def __init__(self, total, descuento):
        self._total = total
        self._descuento = descuento

    def a_pagar(self):
        return self._descuento.aplicar(self._total)

print(Pedido(100, SinDescuento()).a_pagar())  # 100
print(Pedido(100, Vip()).a_pagar())           # 80.0
