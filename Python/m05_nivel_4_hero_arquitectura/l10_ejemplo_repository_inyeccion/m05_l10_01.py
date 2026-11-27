from abc import ABC, abstractmethod
from dataclasses import dataclass
from typing import Optional

@dataclass
class Tarea:
    id: int
    titulo: str
    completada: bool = False

class RepositorioTareas(ABC):
    @abstractmethod
    def agregar(self, titulo: str) -> Tarea:
        """Crea una tarea con un id nuevo y la guarda."""

    @abstractmethod
    def obtener(self, id: int) -> Optional[Tarea]:
        """Devuelve una copia de la tarea o None si no existe."""

    @abstractmethod
    def listar(self) -> list:
        """Devuelve una lista nueva con copias de las tareas."""

    @abstractmethod
    def guardar(self, tarea: Tarea) -> None:
        """Actualiza una tarea ya existente."""
