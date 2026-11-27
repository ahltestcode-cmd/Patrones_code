from abc import ABC, abstractmethod
from dataclasses import dataclass

@dataclass
class Registro:
    nombre: str
    email: str
    edad: int

class Manejador(ABC):
    def __init__(self):
        self._siguiente = None

    def enlazar(self, siguiente):
        self._siguiente = siguiente
        return siguiente

    def validar(self, registro):
        error = self._comprobar(registro)
        if error is not None:
            return error
        if self._siguiente is not None:
            return self._siguiente.validar(registro)
        return None

    @abstractmethod
    def _comprobar(self, registro):
        ...

class NombreObligatorio(Manejador):
    def _comprobar(self, registro):
        if not registro.nombre.strip():
            return "El nombre es obligatorio"
        return None

class EmailValido(Manejador):
    def _comprobar(self, registro):
        if "@" not in registro.email:
            return "El email no es válido"
        return None

class EdadMinima(Manejador):
    def __init__(self, minima=18):
        super().__init__()
        self._minima = minima

    def _comprobar(self, registro):
        if registro.edad < self._minima:
            return f"Edad mínima: {self._minima}"
        return None

def crear_cadena():
    nombre = NombreObligatorio()
    nombre.enlazar(EmailValido()).enlazar(EdadMinima())
    return nombre
