from abc import ABC, abstractmethod

class Trabajador(ABC):
    @abstractmethod
    def trabajar(self): ...
    @abstractmethod
    def comer(self): ...

class Robot(Trabajador):
    def trabajar(self):
        return "trabajando"
    def comer(self):
        pass  # un robot no come: método sobrante
