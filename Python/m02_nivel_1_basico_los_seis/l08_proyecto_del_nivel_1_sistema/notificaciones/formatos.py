from abc import ABC, abstractmethod

class Formato(ABC):
    @abstractmethod
    def dar_formato(self, mensaje) -> str:
        ...

class FormatoPlano(Formato):
    def dar_formato(self, mensaje) -> str:
        return f"[{mensaje.prioridad.upper()}] {mensaje.asunto}: {mensaje.cuerpo}"

class FormatoHtml(Formato):
    def dar_formato(self, mensaje) -> str:
        return f"<h1>{mensaje.asunto}</h1><p>{mensaje.cuerpo}</p>"
