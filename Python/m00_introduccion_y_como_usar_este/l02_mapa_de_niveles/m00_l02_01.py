from abc import ABC, abstractmethod

class Figura(ABC):
    @abstractmethod
    def area(self) -> float: ...

class Cuadrado(Figura):
    def __init__(self, lado: float):
        self.lado = lado
    def area(self) -> float:
        return self.lado ** 2

figuras: list[Figura] = [Cuadrado(2), Cuadrado(3)]
print([f.area() for f in figuras])  # [4, 9]
