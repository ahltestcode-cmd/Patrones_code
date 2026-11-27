from abc import ABC, abstractmethod
from dataclasses import dataclass

@dataclass(frozen=True)
class Linea:
    nombre: str
    precio: float
    cantidad: int

@dataclass(frozen=True)
class Pedido:
    id: int
    cliente: str
    tipo: str
    total: float

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, bruto):
        ...

class SinDescuento(Descuento):
    def aplicar(self, bruto):
        return bruto

class DescuentoPorcentual(Descuento):
    def __init__(self, factor):
        self._factor = factor

    def aplicar(self, bruto):
        return bruto * self._factor

class RepositorioPedidos(ABC):
    @abstractmethod
    def agregar(self, pedido):
        ...

    @abstractmethod
    def listar(self):
        ...

class Notificador(ABC):
    @abstractmethod
    def avisar(self, mensaje):
        ...

class PedidoServicio:
    def __init__(self, repositorio, notificador, descuentos):
        self._repositorio = repositorio
        self._notificador = notificador
        self._descuentos = descuentos

    def crear(self, cliente, tipo, lineas):
        if not lineas:
            raise ValueError("pedido vacio")
        if tipo not in self._descuentos:
            raise ValueError("tipo desconocido: " + tipo)
        bruto = sum(linea.precio * linea.cantidad for linea in lineas)
        total = round(self._descuentos[tipo].aplicar(bruto), 2)
        pedido = Pedido(len(self._repositorio.listar()) + 1, cliente, tipo, total)
        self._repositorio.agregar(pedido)
        self._notificador.avisar(f"Pedido de {cliente}: {total:.2f}")
        return pedido

    def listar(self):
        return self._repositorio.listar()
