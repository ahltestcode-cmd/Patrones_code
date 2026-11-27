from abc import ABC, abstractmethod

class Observador(ABC):
    @abstractmethod
    def actualizar(self, evento: str) -> None:
        ...

class RegistroAuditoria(Observador):
    def __init__(self):
        self.lineas = []

    def actualizar(self, evento: str) -> None:
        self.lineas.append(evento)

class ContadorEnvios(Observador):
    def __init__(self):
        self.total = 0

    def actualizar(self, evento: str) -> None:
        self.total += 1
