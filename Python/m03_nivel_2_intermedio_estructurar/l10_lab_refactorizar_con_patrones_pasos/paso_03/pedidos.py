from abc import ABC, abstractmethod

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, importe):
        ...

class SinDescuento(Descuento):
    def aplicar(self, importe):
        return importe

class DescuentoVip(Descuento):
    def aplicar(self, importe):
        return importe * 0.9

class DescuentoEmpleado(Descuento):
    def aplicar(self, importe):
        return importe * 0.8

class Estado:
    nombre = ""

    def pagar(self, pedido):
        raise ValueError("No se puede pagar en estado " + self.nombre)

    def enviar(self, pedido):
        raise ValueError("No se puede enviar en estado " + self.nombre)

class Nuevo(Estado):
    nombre = "nuevo"

    def pagar(self, pedido):
        pedido.cambiar_estado(Pagado())

class Pagado(Estado):
    nombre = "pagado"

    def enviar(self, pedido):
        pedido.cambiar_estado(Enviado())

class Enviado(Estado):
    nombre = "enviado"

class Pedido:
    def __init__(self, base, descuento=None):
        self.base = base
        self._descuento = descuento or SinDescuento()
        self._estado = Nuevo()

    @property
    def estado(self):
        return self._estado.nombre

    def cambiar_estado(self, estado):
        self._estado = estado

    def extras(self):
        return 0

    def total(self):
        return self._descuento.aplicar(self.base + self.extras())

    def pagar(self):
        self._estado.pagar(self)

    def enviar(self):
        self._estado.enviar(self)

class PedidoRegalo(Pedido):
    def extras(self):
        return 3

class PedidoExpress(Pedido):
    def extras(self):
        return 5

class PedidoRegaloExpress(Pedido):
    def extras(self):
        return 8
