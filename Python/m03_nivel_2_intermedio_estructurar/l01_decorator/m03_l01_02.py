from abc import ABC, abstractmethod

class Bebida(ABC):
    @abstractmethod
    def descripcion(self) -> str: ...

    @abstractmethod
    def precio(self) -> float: ...

class Cafe(Bebida):
    def descripcion(self) -> str:
        return "Café"

    def precio(self) -> float:
        return 2.0

class Decorador(Bebida):
    def __init__(self, bebida: Bebida):
        self._bebida = bebida

    def descripcion(self) -> str:
        return self._bebida.descripcion()

    def precio(self) -> float:
        return self._bebida.precio()

class Leche(Decorador):
    def descripcion(self) -> str:
        return self._bebida.descripcion() + ", leche"

    def precio(self) -> float:
        return self._bebida.precio() + 0.5

class Caramelo(Decorador):
    def descripcion(self) -> str:
        return self._bebida.descripcion() + ", caramelo"

    def precio(self) -> float:
        return self._bebida.precio() + 0.75

bebida = Caramelo(Leche(Cafe()))
print(bebida.descripcion())  # Café, leche, caramelo
print(bebida.precio())       # 3.25

doble = Caramelo(Caramelo(Cafe()))
print(doble.descripcion())   # Café, caramelo, caramelo
print(doble.precio())        # 3.5
