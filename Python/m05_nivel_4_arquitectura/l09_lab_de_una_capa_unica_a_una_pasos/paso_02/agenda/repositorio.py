from abc import ABC, abstractmethod
from agenda.dominio import Contacto

class RepositorioContactos(ABC):
    @abstractmethod
    def agregar(self, contacto: Contacto) -> None: ...

    @abstractmethod
    def listar(self) -> list[Contacto]: ...

    @abstractmethod
    def existe_correo(self, correo: str) -> bool: ...

class RepositorioMemoria(RepositorioContactos):
    def __init__(self) -> None:
        self._contactos: list[Contacto] = []

    def agregar(self, contacto: Contacto) -> None:
        self._contactos.append(contacto)

    def listar(self) -> list[Contacto]:
        return list(self._contactos)

    def existe_correo(self, correo: str) -> bool:
        return any(c.correo.lower() == correo.lower() for c in self._contactos)
