from abc import ABC, abstractmethod

class Tarifa(ABC):
    @abstractmethod
    def calcular(self, peso_kg: float) -> float: ...

class TarifaEstandar(Tarifa):
    def calcular(self, peso_kg):
        return 3.0 + 0.5 * peso_kg

class Envio:
    def __init__(self, tarifa: Tarifa):
        self._tarifa = tarifa

    def coste(self, peso_kg):
        return self._tarifa.calcular(peso_kg)

class TarifaFalsa(Tarifa):
    def calcular(self, peso_kg):
        return 99.0

# 1) La estrategia sola
assert TarifaEstandar().calcular(2) == 4.0
# 2) El contexto delega en lo que recibe
assert Envio(TarifaFalsa()).coste(1000) == 99.0
print("OK")  # OK
