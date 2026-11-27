from abc import ABC, abstractmethod

class Validador(ABC):
    def __init__(self, siguiente: "Validador | None" = None):
        self._siguiente = siguiente

    def validar(self, texto: str) -> str | None:
        error = self._comprobar(texto)
        if error is not None:
            return error
        if self._siguiente is not None:
            return self._siguiente.validar(texto)
        return None

    @abstractmethod
    def _comprobar(self, texto: str) -> str | None:
        ...

class LongitudMinima(Validador):
    def __init__(self, minimo: int, siguiente: Validador | None = None):
        super().__init__(siguiente)
        self._minimo = minimo

    def _comprobar(self, texto: str) -> str | None:
        if len(texto) < self._minimo:
            return f"Mínimo {self._minimo} caracteres"
        return None

class ContieneDigito(Validador):
    def _comprobar(self, texto: str) -> str | None:
        if any(c.isdigit() for c in texto):
            return None
        return "Falta un dígito"

class SinEspacios(Validador):
    def _comprobar(self, texto: str) -> str | None:
        if " " in texto:
            return "No debe tener espacios"
        return None
