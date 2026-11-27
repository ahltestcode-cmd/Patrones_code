from abc import ABC, abstractmethod
from dataclasses import dataclass, replace

@dataclass(frozen=True)
class Tarea:
    id: int
    titulo: str
    hecha: bool = False

class RepositorioTareas(ABC):
    @abstractmethod
    def guardar(self, tarea: Tarea) -> None:
        ...

    @abstractmethod
    def obtener(self, id: int) -> Tarea | None:
        ...

    @abstractmethod
    def listar(self) -> list[Tarea]:
        ...

class RepositorioMemoria(RepositorioTareas):
    def __init__(self):
        self._datos: dict[int, Tarea] = {}

    def guardar(self, tarea: Tarea) -> None:
        self._datos[tarea.id] = tarea

    def obtener(self, id: int) -> Tarea | None:
        return self._datos.get(id)

    def listar(self) -> list[Tarea]:
        return list(self._datos.values())

class ServicioTareas:
    def __init__(self, repositorio: RepositorioTareas):
        self._repositorio = repositorio

    def crear(self, titulo: str) -> Tarea:
        tarea = Tarea(len(self._repositorio.listar()) + 1, titulo)
        self._repositorio.guardar(tarea)
        return tarea

    def completar(self, id: int) -> None:
        tarea = self._repositorio.obtener(id)
        if tarea is None:
            raise KeyError(id)
        self._repositorio.guardar(replace(tarea, hecha=True))

    def pendientes(self) -> list[Tarea]:
        return [t for t in self._repositorio.listar() if not t.hecha]
