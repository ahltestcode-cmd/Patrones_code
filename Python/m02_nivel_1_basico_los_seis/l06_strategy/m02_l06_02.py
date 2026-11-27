from abc import ABC, abstractmethod

class Tarifa(ABC):                      # Strategy
    @abstractmethod
    def calcular(self, peso_kg: float) -> float:
        ...

class TarifaEstandar(Tarifa):           # ConcreteStrategy
    def calcular(self, peso_kg):
        return 3.0 + 0.5 * peso_kg

class TarifaExpress(Tarifa):            # ConcreteStrategy
    def calcular(self, peso_kg):
        return 8.0 + 1.0 * peso_kg

class Envio:                            # Context
    def __init__(self, tarifa: Tarifa):
        self._tarifa = tarifa

    def coste(self, peso_kg):
        return self._tarifa.calcular(peso_kg)

print(Envio(TarifaEstandar()).coste(2))  # 4.0
print(Envio(TarifaExpress()).coste(2))   # 10.0
