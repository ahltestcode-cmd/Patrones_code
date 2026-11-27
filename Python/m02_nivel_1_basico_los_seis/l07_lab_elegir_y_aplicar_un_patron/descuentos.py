from abc import ABC, abstractmethod

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, importe: float) -> float: ...

class SinDescuento(Descuento):
    def aplicar(self, importe: float) -> float:
        return importe

class Porcentaje(Descuento):
    def __init__(self, porcentaje: float) -> None:
        self._porcentaje = porcentaje

    def aplicar(self, importe: float) -> float:
        return importe * (1 - self._porcentaje / 100)

class Fijo(Descuento):
    def __init__(self, cantidad: float) -> None:
        self._cantidad = cantidad

    def aplicar(self, importe: float) -> float:
        return max(0.0, importe - self._cantidad)

class Carrito:
    def __init__(self, descuento: Descuento) -> None:
        self._descuento = descuento
        self._precios: list[float] = []

    def anadir(self, precio: float) -> None:
        self._precios.append(precio)

    def cambiar_descuento(self, descuento: Descuento) -> None:
        self._descuento = descuento

    def total(self) -> float:
        return self._descuento.aplicar(sum(self._precios))
