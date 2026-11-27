from abc import ABC, abstractmethod

class Texto(ABC):
    @abstractmethod
    def render(self) -> str:
        ...

class TextoSimple(Texto):
    def __init__(self, contenido: str):
        self._contenido = contenido

    def render(self) -> str:
        return self._contenido

class DecoradorTexto(Texto, ABC):
    def __init__(self, interno: Texto):
        self._interno = interno

class Corchetes(DecoradorTexto):
    def render(self) -> str:
        return f"[{self._interno.render()}]"

class Exclamacion(DecoradorTexto):
    def render(self) -> str:
        return f"{self._interno.render()}!"
