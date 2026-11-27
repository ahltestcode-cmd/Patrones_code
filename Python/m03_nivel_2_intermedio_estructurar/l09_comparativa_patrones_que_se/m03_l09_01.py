from abc import ABC, abstractmethod

class Descuento(ABC):  # Strategy
    @abstractmethod
    def aplicar(self, precio): ...

class SinDescuento(Descuento):
    def aplicar(self, precio):
        return precio

class DescuentoDiez(Descuento):
    def aplicar(self, precio):
        return precio * 0.9

class Compra:
    def __init__(self, descuento):
        self.descuento = descuento

    def total(self, precio):
        return self.descuento.aplicar(precio)

# El cliente elige la estrategia desde fuera
compra = Compra(SinDescuento())
print(compra.total(100))  # 100
compra.descuento = DescuentoDiez()
print(compra.total(100))  # 90.0

class Estado(ABC):  # State
    @abstractmethod
    def pulsar(self, lampara): ...

class Apagada(Estado):
    def pulsar(self, lampara):
        print("Se enciende")
        lampara.estado = Encendida()  # el estado decide la transición

class Encendida(Estado):
    def pulsar(self, lampara):
        print("Se apaga")
        lampara.estado = Apagada()

class Lampara:
    def __init__(self):
        self.estado = Apagada()

    def pulsar(self):
        self.estado.pulsar(self)

lampara = Lampara()
lampara.pulsar()  # Se enciende
lampara.pulsar()  # Se apaga
