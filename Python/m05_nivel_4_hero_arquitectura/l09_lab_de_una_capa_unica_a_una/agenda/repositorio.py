from abc import ABC, abstractmethod
from pathlib import Path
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

class RepositorioArchivo(RepositorioContactos):
    def __init__(self, ruta: str) -> None:
        self._ruta = Path(ruta)

    def agregar(self, contacto: Contacto) -> None:
        nombre = contacto.nombre.replace(";", ",")
        with self._ruta.open("a", encoding="utf-8") as f:
            f.write(f"{nombre};{contacto.correo}\n")

    def listar(self) -> list[Contacto]:
        if not self._ruta.exists():
            return []
        contactos = []
        for linea in self._ruta.read_text(encoding="utf-8").splitlines():
            if linea.strip():
                nombre, correo = linea.split(";", 1)
                contactos.append(Contacto(nombre, correo))
        return contactos

    def existe_correo(self, correo: str) -> bool:
        return any(c.correo.lower() == correo.lower() for c in self.listar())
