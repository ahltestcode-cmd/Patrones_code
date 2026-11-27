from abc import ABC, abstractmethod

class Observador(ABC):
    @abstractmethod
    def actualizar(self, producto: str, cantidad: int) -> None: ...

class Inventario:
    def __init__(self) -> None:
        self._observadores: list[Observador] = []

    def suscribir(self, observador: Observador) -> None:
        self._observadores.append(observador)

    def cancelar(self, observador: Observador) -> None:
        self._observadores.remove(observador)

    def establecer_stock(self, producto: str, cantidad: int) -> None:
        for observador in list(self._observadores):
            observador.actualizar(producto, cantidad)

class AlertaStockBajo(Observador):
    def __init__(self, umbral: int) -> None:
        self._umbral = umbral
        self.alertas: list[str] = []

    def actualizar(self, producto: str, cantidad: int) -> None:
        if cantidad < self._umbral:
            self.alertas.append(f"Stock bajo de {producto}: {cantidad}")
