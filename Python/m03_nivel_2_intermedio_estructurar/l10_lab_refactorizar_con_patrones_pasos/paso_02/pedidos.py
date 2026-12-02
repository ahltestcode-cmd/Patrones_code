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

class Pedido:
    def __init__(self, base, descuento=None):
        self.base = base
        self._descuento = descuento or SinDescuento()
        self.estado = "nuevo"

    def extras(self):
        return 0

    def total(self):
        return self._descuento.aplicar(self.base + self.extras())

    def pagar(self):
        if self.estado == "nuevo":
            self.estado = "pagado"
        else:
            raise ValueError("No se puede pagar en estado " + self.estado)

    def enviar(self):
        if self.estado == "pagado":
            self.estado = "enviado"
        else:
            raise ValueError("No se puede enviar en estado " + self.estado)

class PedidoRegalo(Pedido):
    def extras(self):
        return 3

class PedidoExpress(Pedido):
    def extras(self):
        return 5

class PedidoRegaloExpress(Pedido):
    def extras(self):
        return 8
