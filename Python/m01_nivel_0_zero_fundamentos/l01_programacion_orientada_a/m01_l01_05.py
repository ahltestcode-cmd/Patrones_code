from abc import ABC, abstractmethod
import math

class Figura(ABC):
    @abstractmethod
    def area(self):
        ...

class Cuadrado(Figura):
    def __init__(self, lado):
        self._lado = lado
    def area(self):
        return self._lado ** 2

class Circulo(Figura):
    def __init__(self, radio):
        self._radio = radio
    def area(self):
        return math.pi * self._radio ** 2

for f in [Cuadrado(2), Circulo(1)]:
    print(f"{f.area():.2f}")  # 4.00 y 3.14

try:
    Figura()
except TypeError as e:
    print("No se puede instanciar:", e)
