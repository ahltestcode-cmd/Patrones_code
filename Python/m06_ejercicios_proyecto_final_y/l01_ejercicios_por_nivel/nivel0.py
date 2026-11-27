import math
from abc import ABC, abstractmethod

class Forma(ABC):
    @abstractmethod
    def area(self) -> float:
        ...

class Rectangulo(Forma):
    def __init__(self, ancho: float, alto: float):
        if ancho < 0 or alto < 0:
            raise ValueError("Las medidas no pueden ser negativas")
        self._ancho = ancho
        self._alto = alto

    def area(self) -> float:
        return self._ancho * self._alto

class Circulo(Forma):
    def __init__(self, radio: float):
        if radio < 0:
            raise ValueError("Las medidas no pueden ser negativas")
        self._radio = radio

    def area(self) -> float:
        return math.pi * self._radio ** 2

def area_total(formas) -> float:
    return sum(f.area() for f in formas)
