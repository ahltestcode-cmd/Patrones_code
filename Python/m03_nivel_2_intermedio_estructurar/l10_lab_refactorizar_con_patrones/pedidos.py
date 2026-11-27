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

class Servicio(ABC):
    @abstractmethod
    def coste(self):
        ...

    @abstractmethod
    def descripcion(self):
        ...

class Articulos(Servicio):
    def __init__(self, importe):
        self._importe = importe

    def coste(self):
        return self._importe

    def descripcion(self):
        return "articulos"

class Regalo(Servicio):
    def __init__(self, interior):
        self._interior = interior

    def coste(self):
        return self._interior.coste() + 3

    def descripcion(self):
        return self._interior.descripcion() + " + regalo"

class Express(Servicio):
    def __init__(self, interior):
        self._interior = interior

    def coste(self):
        return self._interior.coste() + 5

    def descripcion(self):
        return self._interior.descripcion() + " + express"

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
    def __init__(self, servicio, descuento=None):
        self._servicio = servicio
        self._descuento = descuento or SinDescuento()
        self._estado = Nuevo()

    @property
    def estado(self):
        return self._estado.nombre

    def cambiar_estado(self, estado):
        self._estado = estado

    def total(self):
        return self._descuento.aplicar(self._servicio.coste())

    def pagar(self):
        self._estado.pagar(self)

    def enviar(self):
        self._estado.enviar(self)
