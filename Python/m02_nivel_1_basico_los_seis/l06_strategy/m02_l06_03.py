from abc import ABC, abstractmethod

class Tarifa(ABC):
    @abstractmethod
    def calcular(self, peso_kg: float) -> float: ...

class TarifaEstandar(Tarifa):
    def calcular(self, peso_kg):
        return 3.0 + 0.5 * peso_kg

class TarifaExpress(Tarifa):
    def calcular(self, peso_kg):
        return 8.0 + 1.0 * peso_kg

class Envio:
    def __init__(self, tarifa: Tarifa):
        self._tarifa = tarifa

    def cambiar_tarifa(self, tarifa: Tarifa):
        self._tarifa = tarifa

    def coste(self, peso_kg):
        return self._tarifa.calcular(peso_kg)

envio = Envio(TarifaEstandar())
print(envio.coste(4))   # 5.0
envio.cambiar_tarifa(TarifaExpress())
print(envio.coste(4))   # 12.0
