from abc import ABC, abstractmethod

class EstrategiaEnvio(ABC):
    @abstractmethod
    def coste(self, peso: float) -> float:
        ...

class EnvioEstandar(EstrategiaEnvio):
    def coste(self, peso: float) -> float:
        return 3.0 + 0.5 * peso

class EnvioExpress(EstrategiaEnvio):
    def coste(self, peso: float) -> float:
        return 8.0 + 1.0 * peso

class Recogida(EstrategiaEnvio):
    def coste(self, peso: float) -> float:
        return 0.0

class Envio:
    def __init__(self, estrategia: EstrategiaEnvio):
        self._estrategia = estrategia

    def cambiar(self, estrategia: EstrategiaEnvio) -> None:
        self._estrategia = estrategia

    def coste(self, peso: float) -> float:
        return self._estrategia.coste(peso)
